using System.Drawing;
using System.Windows.Forms;

namespace WinformMonitor;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        metricsTable = new TableLayoutPanel();
        headerLabel = new Label();
        cpuLabel = new Label();
        cpuProgressBar = new ProgressBar();
        cpuValueLabel = new Label();
        memoryLabel = new Label();
        memoryProgressBar = new ProgressBar();
        memoryValueLabel = new Label();
        diskLabel = new Label();
        diskProgressBar = new ProgressBar();
        diskValueLabel = new Label();
        networkLabel = new Label();
        networkValueLabel = new Label();
        alwaysOnTopCheckBox = new CheckBox();
        SuspendLayout();
        // 
        // metricsTable
        // 
        metricsTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        metricsTable.BackColor = Color.Transparent;
        metricsTable.ColumnCount = 3;
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        metricsTable.Controls.Add(cpuLabel, 0, 0);
        metricsTable.Controls.Add(cpuProgressBar, 1, 0);
        metricsTable.Controls.Add(cpuValueLabel, 2, 0);
        metricsTable.Controls.Add(memoryLabel, 0, 1);
        metricsTable.Controls.Add(memoryProgressBar, 1, 1);
        metricsTable.Controls.Add(memoryValueLabel, 2, 1);
        metricsTable.Controls.Add(diskLabel, 0, 2);
        metricsTable.Controls.Add(diskProgressBar, 1, 2);
        metricsTable.Controls.Add(diskValueLabel, 2, 2);
        metricsTable.Controls.Add(networkLabel, 0, 3);
        metricsTable.Controls.Add(networkValueLabel, 1, 3);
        metricsTable.Location = new Point(14, 58);
        metricsTable.Margin = new Padding(4);
        metricsTable.Name = "metricsTable";
        metricsTable.RowCount = 4;
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        metricsTable.Size = new Size(356, 140);
        metricsTable.TabIndex = 0;
        // 
        // headerLabel
        // 
        headerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        headerLabel.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point);
        headerLabel.ForeColor = Color.White;
        headerLabel.Location = new Point(12, 16);
        headerLabel.Name = "headerLabel";
        headerLabel.Size = new Size(358, 32);
        headerLabel.TabIndex = 1;
        headerLabel.Text = "Resource Monitor";
        headerLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cpuLabel
        // 
        cpuLabel.AutoSize = true;
        cpuLabel.Dock = DockStyle.Fill;
        cpuLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        cpuLabel.ForeColor = Color.Gainsboro;
        cpuLabel.Location = new Point(6, 0);
        cpuLabel.Name = "cpuLabel";
        cpuLabel.Size = new Size(117, 35);
        cpuLabel.TabIndex = 0;
        cpuLabel.Text = "CPU";
        cpuLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cpuProgressBar
        // 
        cpuProgressBar.Dock = DockStyle.Fill;
        cpuProgressBar.ForeColor = Color.MediumPurple;
        cpuProgressBar.Location = new Point(129, 3);
        cpuProgressBar.MarqueeAnimationSpeed = 0;
        cpuProgressBar.Maximum = 100;
        cpuProgressBar.Name = "cpuProgressBar";
        cpuProgressBar.Size = new Size(154, 29);
        cpuProgressBar.Step = 1;
        cpuProgressBar.Style = ProgressBarStyle.Continuous;
        cpuProgressBar.TabIndex = 1;
        // 
        // cpuValueLabel
        // 
        cpuValueLabel.AutoSize = true;
        cpuValueLabel.Dock = DockStyle.Fill;
        cpuValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        cpuValueLabel.ForeColor = Color.White;
        cpuValueLabel.Location = new Point(289, 0);
        cpuValueLabel.Name = "cpuValueLabel";
        cpuValueLabel.Size = new Size(66, 35);
        cpuValueLabel.TabIndex = 2;
        cpuValueLabel.Text = "0%";
        cpuValueLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // memoryLabel
        // 
        memoryLabel.AutoSize = true;
        memoryLabel.Dock = DockStyle.Fill;
        memoryLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        memoryLabel.ForeColor = Color.Gainsboro;
        memoryLabel.Location = new Point(6, 35);
        memoryLabel.Name = "memoryLabel";
        memoryLabel.Size = new Size(117, 35);
        memoryLabel.TabIndex = 3;
        memoryLabel.Text = "Memory";
        memoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // memoryProgressBar
        // 
        memoryProgressBar.Dock = DockStyle.Fill;
        memoryProgressBar.ForeColor = Color.DeepSkyBlue;
        memoryProgressBar.Location = new Point(129, 38);
        memoryProgressBar.MarqueeAnimationSpeed = 0;
        memoryProgressBar.Maximum = 100;
        memoryProgressBar.Name = "memoryProgressBar";
        memoryProgressBar.Size = new Size(154, 29);
        memoryProgressBar.Step = 1;
        memoryProgressBar.Style = ProgressBarStyle.Continuous;
        memoryProgressBar.TabIndex = 4;
        // 
        // memoryValueLabel
        // 
        memoryValueLabel.AutoSize = true;
        memoryValueLabel.Dock = DockStyle.Fill;
        memoryValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        memoryValueLabel.ForeColor = Color.White;
        memoryValueLabel.Location = new Point(289, 35);
        memoryValueLabel.Name = "memoryValueLabel";
        memoryValueLabel.Size = new Size(66, 35);
        memoryValueLabel.TabIndex = 5;
        memoryValueLabel.Text = "0 MB";
        memoryValueLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // diskLabel
        // 
        diskLabel.AutoSize = true;
        diskLabel.Dock = DockStyle.Fill;
        diskLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        diskLabel.ForeColor = Color.Gainsboro;
        diskLabel.Location = new Point(6, 70);
        diskLabel.Name = "diskLabel";
        diskLabel.Size = new Size(117, 35);
        diskLabel.TabIndex = 6;
        diskLabel.Text = "System Drive";
        diskLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // diskProgressBar
        // 
        diskProgressBar.Dock = DockStyle.Fill;
        diskProgressBar.ForeColor = Color.MediumSeaGreen;
        diskProgressBar.Location = new Point(129, 73);
        diskProgressBar.MarqueeAnimationSpeed = 0;
        diskProgressBar.Maximum = 100;
        diskProgressBar.Name = "diskProgressBar";
        diskProgressBar.Size = new Size(154, 29);
        diskProgressBar.Step = 1;
        diskProgressBar.Style = ProgressBarStyle.Continuous;
        diskProgressBar.TabIndex = 7;
        // 
        // diskValueLabel
        // 
        diskValueLabel.AutoSize = true;
        diskValueLabel.Dock = DockStyle.Fill;
        diskValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        diskValueLabel.ForeColor = Color.White;
        diskValueLabel.Location = new Point(289, 70);
        diskValueLabel.Name = "diskValueLabel";
        diskValueLabel.Size = new Size(66, 35);
        diskValueLabel.TabIndex = 8;
        diskValueLabel.Text = "0 GB";
        diskValueLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // networkLabel
        // 
        networkLabel.AutoSize = true;
        networkLabel.Dock = DockStyle.Fill;
        networkLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        networkLabel.ForeColor = Color.Gainsboro;
        networkLabel.Location = new Point(6, 105);
        networkLabel.Name = "networkLabel";
        networkLabel.Size = new Size(117, 35);
        networkLabel.TabIndex = 9;
        networkLabel.Text = "Network";
        networkLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // networkValueLabel
        // 
        networkValueLabel.AutoSize = true;
        metricsTable.SetColumnSpan(networkValueLabel, 2);
        networkValueLabel.Dock = DockStyle.Fill;
        networkValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        networkValueLabel.ForeColor = Color.White;
        networkValueLabel.Location = new Point(129, 105);
        networkValueLabel.Name = "networkValueLabel";
        networkValueLabel.Size = new Size(226, 35);
        networkValueLabel.TabIndex = 10;
        networkValueLabel.Text = "0 MB/s";
        networkValueLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // alwaysOnTopCheckBox
        // 
        alwaysOnTopCheckBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        alwaysOnTopCheckBox.AutoSize = true;
        alwaysOnTopCheckBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        alwaysOnTopCheckBox.ForeColor = Color.WhiteSmoke;
        alwaysOnTopCheckBox.Location = new Point(14, 214);
        alwaysOnTopCheckBox.Name = "alwaysOnTopCheckBox";
        alwaysOnTopCheckBox.Size = new Size(99, 19);
        alwaysOnTopCheckBox.TabIndex = 2;
        alwaysOnTopCheckBox.Text = "Always on top";
        alwaysOnTopCheckBox.UseVisualStyleBackColor = true;
        alwaysOnTopCheckBox.CheckedChanged += alwaysOnTopCheckBox_CheckedChanged;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(22, 24, 32);
        ClientSize = new Size(384, 248);
        Controls.Add(alwaysOnTopCheckBox);
        Controls.Add(metricsTable);
        Controls.Add(headerLabel);
        DoubleBuffered = true;
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        MinimumSize = new Size(400, 287);
        Name = "Form1";
        Padding = new Padding(10);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Winform Resource Monitor";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel metricsTable;
    private Label headerLabel;
    private Label cpuLabel;
    private ProgressBar cpuProgressBar;
    private Label cpuValueLabel;
    private Label memoryLabel;
    private ProgressBar memoryProgressBar;
    private Label memoryValueLabel;
    private Label diskLabel;
    private ProgressBar diskProgressBar;
    private Label diskValueLabel;
    private Label networkLabel;
    private Label networkValueLabel;
    private CheckBox alwaysOnTopCheckBox;
}
