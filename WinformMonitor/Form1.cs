using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.Devices;
using Timer = System.Windows.Forms.Timer;

namespace WinformMonitor;

public partial class Form1 : Form
{
    private readonly PerformanceCounter _cpuCounter;
    private readonly PerformanceCounter _availableMemoryCounter;
    private readonly List<PerformanceCounter> _networkCounters;
    private readonly Timer _updateTimer;
    private readonly double _totalMemoryMb;
    private readonly DriveInfo _systemDrive;
    private readonly ITaskbarList3? _taskbar;

    public Form1()
    {
        InitializeComponent();

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        UpdateStyles();

        _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        _availableMemoryCounter = new PerformanceCounter("Memory", "Available MBytes");
        _networkCounters = CreateNetworkCounters();
        _systemDrive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
        _taskbar = InitializeTaskbar();

        _totalMemoryMb = new ComputerInfo().TotalPhysicalMemory / 1024d / 1024d;

        // Prime counters so the first tick has real data.
        _ = _cpuCounter.NextValue();
        foreach (var counter in _networkCounters)
        {
            _ = counter.NextValue();
        }

        _updateTimer = new Timer { Interval = 1000 };
        _updateTimer.Tick += (_, _) => RefreshMetrics();
        _updateTimer.Start();

        TopMost = true;
        alwaysOnTopCheckBox.Checked = true;

        RefreshMetrics();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        TryEnableBlur();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var gradient = new LinearGradientBrush(ClientRectangle, ColorPalette.BackgroundTop, ColorPalette.BackgroundBottom, 135f);
        e.Graphics.FillRectangle(gradient, ClientRectangle);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);

        _updateTimer.Stop();
        _updateTimer.Dispose();
        _cpuCounter.Dispose();
        _availableMemoryCounter.Dispose();
        foreach (var counter in _networkCounters)
        {
            counter.Dispose();
        }
    }

    private List<PerformanceCounter> CreateNetworkCounters()
    {
        try
        {
            var category = new PerformanceCounterCategory("Network Interface");

            return category.GetInstanceNames()
                .Where(name => !name.Contains("Loopback", StringComparison.OrdinalIgnoreCase)
                               && !name.Contains("isatap", StringComparison.OrdinalIgnoreCase)
                               && !name.Contains("Teredo", StringComparison.OrdinalIgnoreCase))
                .Select(name => new PerformanceCounter("Network Interface", "Bytes Total/sec", name))
                .ToList();
        }
        catch
        {
            return new List<PerformanceCounter>();
        }
    }

    private void RefreshMetrics()
    {
        UpdateCpu();
        UpdateMemory();
        UpdateDiskUsage();
        UpdateNetwork();
    }

    private void UpdateCpu()
    {
        var cpuUsage = SafeRead(() => _cpuCounter.NextValue());
        cpuProgressBar.Value = (int)Math.Clamp(cpuUsage, 0, 100);
        cpuValueLabel.Text = $"{cpuUsage:F1}%";
        UpdateTaskbarOverlay((int)Math.Clamp(Math.Round(cpuUsage), 0, 999));
    }

    private void UpdateMemory()
    {
        var availableMb = SafeRead(() => _availableMemoryCounter.NextValue());
        var usedMemoryMb = Math.Max(_totalMemoryMb - availableMb, 0);
        var memoryPercent = _totalMemoryMb > 0 ? usedMemoryMb / _totalMemoryMb * 100 : 0;
        memoryProgressBar.Value = (int)Math.Clamp(memoryPercent, 0, 100);
        memoryValueLabel.Text = $"{usedMemoryMb:F0} / {_totalMemoryMb:F0} MB ({memoryPercent:F1}%)";
    }

    private void UpdateNetwork()
    {
        var totalNetworkBytesPerSec = _networkCounters.Sum(counter => SafeRead(() => counter.NextValue()));
        var totalNetworkMbPerSec = totalNetworkBytesPerSec / 1024 / 1024;
        networkValueLabel.Text = $"{totalNetworkMbPerSec:F2} MB/s total";
    }

    private void UpdateDiskUsage()
    {
        if (!_systemDrive.IsReady)
        {
            diskProgressBar.Value = 0;
            diskValueLabel.Text = "N/A";
            return;
        }

        var totalGb = _systemDrive.TotalSize / 1024d / 1024d / 1024d;
        var usedGb = (_systemDrive.TotalSize - _systemDrive.AvailableFreeSpace) / 1024d / 1024d / 1024d;
        var usagePercent = totalGb > 0 ? usedGb / totalGb * 100 : 0;

        diskProgressBar.Value = (int)Math.Clamp(usagePercent, 0, 100);
        diskValueLabel.Text = $"{usedGb:F1} / {totalGb:F1} GB ({usagePercent:F1}%)";
    }

    private float SafeRead(Func<float> read)
    {
        try
        {
            return read();
        }
        catch
        {
            return 0f;
        }
    }

    private void TryEnableBlur()
    {
        try
        {
            var blur = new DwmBlurBehind
            {
                dwFlags = DwmBbEnable,
                fEnable = true,
                hRgnBlur = IntPtr.Zero,
                fTransitionOnMaximized = true
            };

            _ = DwmEnableBlurBehindWindow(Handle, ref blur);
        }
        catch
        {
            // If DWM blur is unavailable (older Windows / disabled composition), quietly fall back.
        }
    }

    private void alwaysOnTopCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        TopMost = alwaysOnTopCheckBox.Checked;
    }

    private static class ColorPalette
    {
        public static readonly Color BackgroundTop = Color.FromArgb(60, 70, 90);
        public static readonly Color BackgroundBottom = Color.FromArgb(25, 26, 34);
    }

    private ITaskbarList3? InitializeTaskbar()
    {
        try
        {
            var taskbarInstance = new TaskbarInstance();
            var taskbar = (ITaskbarList3)taskbarInstance;
            taskbar.HrInit();
            return taskbar;
        }
        catch
        {
            return null;
        }
    }

    private void UpdateTaskbarOverlay(int number)
    {
        if (_taskbar == null || Handle == IntPtr.Zero)
        {
            return;
        }

        try
        {
            using var icon = CreateNumberIcon(number);
            var hIcon = icon.Handle;
            _taskbar.SetOverlayIcon(Handle, hIcon, $"CPU {number}%");
            DestroyIcon(hIcon);
        }
        catch
        {
            // Swallow overlay failures silently to avoid interrupting metric updates.
        }
    }

    private static Icon CreateNumberIcon(int number)
    {
        var size = 32;
        var rect = new Rectangle(0, 0, size, size);
        var text = number.ToString(CultureInfo.InvariantCulture);

        using var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var brush = new LinearGradientBrush(rect, Color.FromArgb(230, 90, 160, 255), Color.FromArgb(230, 70, 130, 200), 135f))
        {
            g.FillEllipse(brush, 1, 1, size - 2, size - 2);
        }

        using (var pen = new Pen(Color.FromArgb(200, 255, 255, 255), 1.2f))
        {
            g.DrawEllipse(pen, 1, 1, size - 2, size - 2);
        }

        using var font = new Font("Segoe UI", 14, FontStyle.Bold, GraphicsUnit.Pixel);
        var textSize = g.MeasureString(text, font);
        var textX = (size - textSize.Width) / 2;
        var textY = (size - textSize.Height) / 2 - 1;
        using var textBrush = new SolidBrush(Color.White);
        g.DrawString(text, font, textBrush, new PointF(textX, textY));

        return Icon.FromHandle(bmp.GetHicon());
    }

    // DWM interop for glass/blur backdrop.
    private const uint DwmBbEnable = 0x00000001;

    [StructLayout(LayoutKind.Sequential)]
    private struct DwmBlurBehind
    {
        public uint dwFlags;
        [MarshalAs(UnmanagedType.Bool)] public bool fEnable;
        public IntPtr hRgnBlur;
        [MarshalAs(UnmanagedType.Bool)] public bool fTransitionOnMaximized;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmEnableBlurBehindWindow(IntPtr hWnd, ref DwmBlurBehind pBlurBehind);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    [ComImport]
    [Guid("56FDF344-FD6D-11d0-958A-006097C9A090")]
    [ClassInterface(ClassInterfaceType.None)]
    private class TaskbarInstance
    {
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EF4A3")]
    private interface ITaskbarList3 : ITaskbarList2
    {
        // ITaskbarList
        new void HrInit();
        new void AddTab(IntPtr hwnd);
        new void DeleteTab(IntPtr hwnd);
        new void ActivateTab(IntPtr hwnd);
        new void SetActiveAlt(IntPtr hwnd);

        // ITaskbarList2
        new void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);

        // ITaskbarList3
        void SetProgressValue(IntPtr hwnd, ulong ullCompleted, ulong ullTotal);
        void SetProgressState(IntPtr hwnd, TaskbarProgressState tbpFlags);
        void RegisterTab(IntPtr hwndTab, IntPtr hwndMDI);
        void UnregisterTab(IntPtr hwndTab);
        void SetTabOrder(IntPtr hwndTab, IntPtr hwndInsertBefore);
        void SetTabActive(IntPtr hwndTab, IntPtr hwndMDI, uint dwReserved);
        void ThumbBarAddButtons(IntPtr hwnd, uint cButtons, IntPtr pButtons);
        void ThumbBarUpdateButtons(IntPtr hwnd, uint cButtons, IntPtr pButtons);
        void ThumbBarSetImageList(IntPtr hwnd, IntPtr himl);
        void SetOverlayIcon(IntPtr hwnd, IntPtr hIcon, [MarshalAs(UnmanagedType.LPWStr)] string? pszDescription);
        void SetThumbnailTooltip(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string pszTip);
        void SetThumbnailClip(IntPtr hwnd, ref Rect prcClip);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("602D4995-B13A-429b-A66E-1935E44F4317")]
    private interface ITaskbarList2 : ITaskbarList
    {
        // ITaskbarList
        new void HrInit();
        new void AddTab(IntPtr hwnd);
        new void DeleteTab(IntPtr hwnd);
        new void ActivateTab(IntPtr hwnd);
        new void SetActiveAlt(IntPtr hwnd);

        // ITaskbarList2
        void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("56FDF342-FD6D-11d0-958A-006097C9A090")]
    private interface ITaskbarList
    {
        void HrInit();
        void AddTab(IntPtr hwnd);
        void DeleteTab(IntPtr hwnd);
        void ActivateTab(IntPtr hwnd);
        void SetActiveAlt(IntPtr hwnd);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int left;
        public int top;
        public int right;
        public int bottom;
    }

    private enum TaskbarProgressState
    {
        NoProgress = 0,
        Indeterminate = 0x1,
        Normal = 0x2,
        Error = 0x4,
        Paused = 0x8
    }
}
