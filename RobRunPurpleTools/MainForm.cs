using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace RobRunPurpleTools;

public sealed class MainForm : Form
{
    readonly Color bg = Color.FromArgb(17, 14, 25);
    readonly Color panel = Color.FromArgb(29, 23, 42);
    readonly Color purple = Color.FromArgb(166, 105, 255);
    readonly TrackBar radius = new() { Minimum = 40, Maximum = 500, Value = 180, TickFrequency = 20, Width = 235 };
    readonly CheckBox circleToggle = new() { Text = "Show FOV circle", Checked = true, AutoSize = true };
    readonly CheckBox crossToggle = new() { Text = "Show center crosshair", Checked = true, AutoSize = true };
    readonly Label radiusValue = new() { AutoSize = true };
    readonly OverlayForm overlay = new();
    readonly string settingsPath = Path.Combine(AppContext.BaseDirectory, "settings.json");

    public MainForm()
    {
        Text = "ROB RUN  /  PURPLE TOOLS";
        Size = new Size(390, 475);
        MinimumSize = MaximumSize = Size;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = bg; ForeColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BuildUi();
        LoadSettings();
        ApplyOverlay();
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.F8) ToggleOverlay(); };
        FormClosing += (_, _) => overlay.Close();
    }

    void BuildUi()
    {
        var header = new Label { Text = "ROB RUN  /  PURPLE TOOLS", Font = new Font("Segoe UI Semibold", 14F), ForeColor = purple, Location = new Point(20, 18), AutoSize = true };
        var sub = new Label { Text = "EXTERNAL VISUAL PANEL     •     WINDOWS 11", ForeColor = Color.Silver, Location = new Point(22, 49), AutoSize = true, Font = new Font("Segoe UI", 7.5F) };
        Controls.Add(header); Controls.Add(sub);
        var tabs = new TabControl { Location = new Point(16, 82), Size = new Size(342, 315), Appearance = TabAppearance.Normal };
        var visuals = new TabPage("VISUALS") { BackColor = panel, ForeColor = Color.White };
        var settings = new TabPage("SETTINGS") { BackColor = panel, ForeColor = Color.White };
        tabs.TabPages.Add(visuals); tabs.TabPages.Add(settings); Controls.Add(tabs);

        circleToggle.Location = new Point(18, 22); crossToggle.Location = new Point(18, 58);
        StyleCheck(circleToggle); StyleCheck(crossToggle);
        visuals.Controls.Add(circleToggle); visuals.Controls.Add(crossToggle);
        var rlabel = new Label { Text = "FOV RADIUS", Location = new Point(18, 111), AutoSize = true, ForeColor = Color.Gainsboro };
        radius.Location = new Point(14, 137); radius.BackColor = panel;
        radiusValue.Location = new Point(270, 144); radiusValue.ForeColor = purple;
        visuals.Controls.Add(rlabel); visuals.Controls.Add(radius); visuals.Controls.Add(radiusValue);
        radius.ValueChanged += (_, _) => { radiusValue.Text = radius.Value + " px"; ApplyOverlay(); SaveSettings(); };
        circleToggle.CheckedChanged += (_, _) => { ApplyOverlay(); SaveSettings(); };
        crossToggle.CheckedChanged += (_, _) => { ApplyOverlay(); SaveSettings(); };

        var about = new Label { Text = "Overlay visual only\\nNo game memory access • No player detection\\nNo automated aiming or anti-cheat bypass.", Location = new Point(18, 205), Size = new Size(295, 65), ForeColor = Color.LightGray };
        visuals.Controls.Add(about);
        var hotkey = new Label { Text = "F8  —  SHOW / HIDE OVERLAY\\nESC  —  CLOSE OVERLAY", Location = new Point(20, 25), AutoSize = true, ForeColor = Color.Gainsboro };
        var save = new Button { Text = "SAVE SETTINGS", Location = new Point(20, 95), Size = new Size(130, 34), FlatStyle = FlatStyle.Flat, BackColor = purple, ForeColor = Color.White };
        save.FlatAppearance.BorderSize = 0; save.Click += (_, _) => SaveSettings();
        settings.Controls.Add(hotkey); settings.Controls.Add(save);

        var bottom = new Label { Text = "PURPLE EDITION  •  COMPACT BUILD", Location = new Point(20, 411), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 7.5F) };
        var toggle = new Button { Text = "TOGGLE OVERLAY  [F8]", Location = new Point(205, 404), Size = new Size(153, 34), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(77, 45, 120), ForeColor = Color.White };
        toggle.FlatAppearance.BorderSize = 0; toggle.Click += (_, _) => ToggleOverlay();
        Controls.Add(bottom); Controls.Add(toggle);
    }

    void StyleCheck(CheckBox c) { c.ForeColor = Color.White; c.BackColor = panel; }
    void ToggleOverlay() { if (overlay.Visible) overlay.Hide(); else { ApplyOverlay(); overlay.Show(); } }
    void ApplyOverlay() { radiusValue.Text = radius.Value + " px"; overlay.Radius = radius.Value; overlay.ShowCircle = circleToggle.Checked; overlay.ShowCross = crossToggle.Checked; overlay.Invalidate(); }
    void SaveSettings()
    {
        try { File.WriteAllText(settingsPath, JsonSerializer.Serialize(new Settings { Radius = radius.Value, Circle = circleToggle.Checked, Cross = crossToggle.Checked })); } catch { }
    }
    void LoadSettings()
    {
        try
        {
            if (!File.Exists(settingsPath)) return;
            var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(settingsPath));
            if (s is null) return;
            radius.Value = Math.Clamp(s.Radius, radius.Minimum, radius.Maximum);
            circleToggle.Checked = s.Circle; crossToggle.Checked = s.Cross;
        } catch { }
    }
    sealed class Settings { public int Radius { get; set; } = 180; public bool Circle { get; set; } = true; public bool Cross { get; set; } = true; }
}

public sealed class OverlayForm : Form
{
    public int Radius { get; set; } = 180;
    public bool ShowCircle { get; set; } = true;
    public bool ShowCross { get; set; } = true;
    public OverlayForm()
    {
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true;
        BackColor = Color.Magenta; TransparencyKey = Color.Magenta;
        Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        KeyPreview = true; KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Hide(); };
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float cx = ClientSize.Width / 2f, cy = ClientSize.Height / 2f;
        using var pen = new Pen(Color.FromArgb(220, 166, 105, 255), 2f);
        if (ShowCircle) e.Graphics.DrawEllipse(pen, cx - Radius, cy - Radius, Radius * 2, Radius * 2);
        if (ShowCross) { e.Graphics.DrawLine(pen, cx - 8, cy, cx + 8, cy); e.Graphics.DrawLine(pen, cx, cy - 8, cx, cy + 8); }
    }
}
