using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[assembly: AssemblyTitle("Priexo Windows and Office Custom Builder")]
[assembly: AssemblyDescription("Combined Cleany-themed host for Priexo Custom WinISOBuilder and Priexo OfficeCustomBuilder")]
[assembly: AssemblyProduct("Priexo Windows and Office Custom Builder")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace PriexoCombinedBuilder
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new CombinedMainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to start Priexo Windows and Office Custom Builder:\r\n\r\n" + ex.Message,
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    // Exact palette extracted from Cleany.exe (Cleany.dll theme BAML)
    internal static class CleanyPalette
    {
        public static readonly Color Bg = Color.FromArgb(0x11, 0x11, 0x13);           // #111113 BgBrush
        public static readonly Color LogBg = Color.FromArgb(0x0D, 0x0D, 0x10);        // #0D0D10 Activity Log
        public static readonly Color Surface = Color.FromArgb(0x18, 0x18, 0x1B);      // #18181B SurfaceBrush
        public static readonly Color Surface2 = Color.FromArgb(0x22, 0x22, 0x26);     // #222226 Surface2Brush
        public static readonly Color Hover = Color.FromArgb(0x2A, 0x2A, 0x2F);        // #2A2A2F HoverBrush
        public static readonly Color Line = Color.FromArgb(0x27, 0x27, 0x2B);         // #27272B LineBrush
        public static readonly Color Border = Color.FromArgb(0x33, 0x33, 0x3A);       // #33333A
        public static readonly Color BorderStrong = Color.FromArgb(0x45, 0x45, 0x4D); // #45454D
        public static readonly Color Text = Color.FromArgb(0xF4, 0xF4, 0xF5);         // #F4F4F5 TextBrush
        public static readonly Color Muted = Color.FromArgb(0xA1, 0xA1, 0xAA);        // #A1A1AA MutedBrush
        public static readonly Color Faint = Color.FromArgb(0x7C, 0x7C, 0x86);        // Readable muted disabled text
        public static readonly Color Ink = Color.FromArgb(0x11, 0x11, 0x13);          // #111113 InkBrush
        public static readonly Color Accent = Color.FromArgb(0x6E, 0xDC, 0x9C);       // #6EDC9C AccentBrush (Mint)
        public static readonly Color AccentHover = Color.FromArgb(0x88, 0xE6, 0xAE);
        public static readonly Color AccentSoftBg = Color.FromArgb(0x17, 0x2B, 0x22); // #1C6EDC9C on #111113
        public static readonly Color AccentCardBg = Color.FromArgb(0x1C, 0x2B, 0x24); // selected card fill
        public static readonly Color Warn = Color.FromArgb(0xF2, 0xC1, 0x4E);         // #F2C14E WarnBrush
        public static readonly Color Danger = Color.FromArgb(0xF8, 0x71, 0x71);       // #F87171 DangerBrush
        public static readonly Color CloseHover = Color.FromArgb(0xE8, 0x11, 0x23);   // #E81123

        // Exact Cleany MainNavTab pills
        public static readonly Color NavInactiveBg = Color.FromArgb(0xFA, 0xCC, 0x15);       // #FACC15
        public static readonly Color NavInactiveBorder = Color.FromArgb(0xFD, 0xE0, 0x47);   // #FDE047
        public static readonly Color NavInactiveHoverBg = Color.FromArgb(0xEA, 0xB3, 0x08);  // #EAB308
        public static readonly Color NavInactiveHoverBdr = Color.FromArgb(0xFE, 0xF0, 0x8A); // #FEF08A
        public static readonly Color NavActiveBg = Color.FromArgb(0xEC, 0x48, 0x99);         // #EC4899
        public static readonly Color NavActiveBorder = Color.FromArgb(0xF4, 0x72, 0xB6);     // #F472B6
        public static readonly Color NavActiveHoverBg = Color.FromArgb(0xDB, 0x27, 0x77);    // #DB2777
        public static readonly Color NavActiveHoverBdr = Color.FromArgb(0xF9, 0xA8, 0xD4);   // #F9A8D4

        public static string ResolveFontName(string preferred, string fallback)
        {
            try
            {
                using (InstalledFontCollection ifc = new InstalledFontCollection())
                {
                    foreach (FontFamily ff in ifc.Families)
                    {
                        if (string.Equals(ff.Name, preferred, StringComparison.OrdinalIgnoreCase))
                        {
                            return preferred;
                        }
                    }
                }
            }
            catch { }
            return fallback;
        }

        public static GraphicsPath RoundedRect(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            if (d <= 0f || d > bounds.Width || d > bounds.Height)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Icon CreateBrandIcon()
        {
            using (Bitmap bmp = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (GraphicsPath bg = RoundedRect(new RectangleF(4, 4, 56, 56), 14))
                using (SolidBrush br = new SolidBrush(Surface))
                using (Pen pen = new Pen(Accent, 3f))
                {
                    g.FillPath(br, bg);
                    g.DrawPath(pen, bg);
                }

                using (GraphicsPath p1 = RoundedRect(new RectangleF(17, 17, 13, 13), 3))
                using (GraphicsPath p2 = RoundedRect(new RectangleF(34, 17, 13, 13), 3))
                using (GraphicsPath p3 = RoundedRect(new RectangleF(17, 34, 13, 13), 3))
                using (GraphicsPath p4 = RoundedRect(new RectangleF(34, 34, 13, 13), 3))
                using (SolidBrush bMint = new SolidBrush(Accent))
                using (SolidBrush bPink = new SolidBrush(NavActiveBg))
                {
                    g.FillPath(bMint, p1);
                    g.FillPath(bMint, p2);
                    g.FillPath(bMint, p3);
                    g.FillPath(bPink, p4);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tmp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }
    }

    internal static class NativeMethods
    {
        public const int WM_NCHITTEST = 0x0084;
        public const int WM_PAINT = 0x000F;
        public const int WM_PRINT = 0x0317;
        public const int WM_PRINTCLIENT = 0x0318;
        public const int WM_ERASEBKGND = 0x0014;
        public const int TCM_ADJUSTRECT = 0x1328;
        public const int HTCLIENT = 1;
        public const int HTCAPTION = 2;
        public const int HTLEFT = 10;
        public const int HTRIGHT = 11;
        public const int HTTOP = 12;
        public const int HTTOPLEFT = 13;
        public const int HTTOPRIGHT = 14;
        public const int HTBOTTOM = 15;
        public const int HTBOTTOMLEFT = 16;
        public const int HTBOTTOMRIGHT = 17;

        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, PreserveSig = true)]
        public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        public static void ApplyDarkWindow(IntPtr handle)
        {
            if (handle == IntPtr.Zero) return;
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
            }
            catch { }
            try
            {
                int round = DWMWCP_ROUND;
                DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));
            }
            catch { }
        }

        public static void ApplyDarkScrollbar(Control c)
        {
            if (c == null || !c.IsHandleCreated) return;
            try
            {
                SetWindowTheme(c.Handle, "DarkMode_Explorer", null);
            }
            catch { }
        }
    }

    // Non-destructive runtime visual adapter: recolors live WinForms controls to Cleany's dark palette
    // WITHOUT modifying a single byte of either embedded executable.
    internal sealed class CleanyThemeAdapter
    {
        private readonly HashSet<Control> _attached = new HashSet<Control>();
        private readonly List<DarkComboSubClass> _comboSubclasses = new List<DarkComboSubClass>();
        private readonly List<DarkProgressSubClass> _progressSubclasses = new List<DarkProgressSubClass>();
        private readonly List<DarkTabSubClass> _tabSubclasses = new List<DarkTabSubClass>();
        private readonly Font _tabActiveFont;
        private readonly Font _tabInactiveFont;
        private readonly string _uiFont;
        private readonly float _dpiScale;
        private bool _applying;

        public CleanyThemeAdapter(string uiFont, float dpiScale)
        {
            _uiFont = uiFont;
            _dpiScale = dpiScale;
            _tabActiveFont = new Font(uiFont, 9.2f, FontStyle.Bold);
            _tabInactiveFont = new Font(uiFont, 9.2f, FontStyle.Regular);
        }

        public void Apply(Control root)
        {
            if (root == null) return;
            WalkAndApply(root);
        }

        public void RefreshOverlays()
        {
            foreach (DarkTabSubClass s in _tabSubclasses)
            {
                s.Invalidate();
            }
        }

        private void WalkAndApply(Control c)
        {
            if (c == null || c.IsDisposed) return;
            AttachHooks(c);
            ApplySingle(c);

            foreach (Control child in c.Controls)
            {
                WalkAndApply(child);
            }
        }

        private void AttachHooks(Control c)
        {
            if (!_attached.Add(c)) return;

            c.BackColorChanged += delegate { if (!_applying) ApplySingle(c); };
            c.ForeColorChanged += delegate { if (!_applying) ApplySingle(c); };
            c.EnabledChanged += delegate { if (!_applying) { ApplySingle(c); c.Invalidate(); } };
            c.ControlAdded += delegate(object s, ControlEventArgs e)
            {
                if (e.Control != null) WalkAndApply(e.Control);
            };

            if (c is Button)
            {
                Button btn = (Button)c;
                btn.Paint += DisabledButton_Paint;
            }
            else if (c is TextBox)
            {
                c.HandleCreated += delegate { NativeMethods.ApplyDarkScrollbar(c); };
                if (c.IsHandleCreated) NativeMethods.ApplyDarkScrollbar(c);
            }
            else if (c is ComboBox)
            {
                ComboBox cb = (ComboBox)c;
                cb.FlatStyle = FlatStyle.Flat;
                cb.DrawMode = DrawMode.OwnerDrawFixed;
                if (cb.ItemHeight < (int)Math.Round(20 * _dpiScale))
                {
                    cb.ItemHeight = (int)Math.Round(20 * _dpiScale);
                }
                cb.DrawItem += DarkCombo_DrawItem;
                _comboSubclasses.Add(new DarkComboSubClass(cb));
            }
            else if (c is ProgressBar)
            {
                ProgressBar pb = (ProgressBar)c;
                _progressSubclasses.Add(new DarkProgressSubClass(pb, _dpiScale));
            }
            else if (c is TabControl)
            {
                TabControl tc = (TabControl)c;
                tc.DrawMode = TabDrawMode.OwnerDrawFixed;
                tc.Padding = new Point((int)Math.Round(12 * _dpiScale), (int)Math.Round(6 * _dpiScale));
                tc.DrawItem += TabControl_DrawItem;
                _tabSubclasses.Add(new DarkTabSubClass(tc, _tabActiveFont, _tabInactiveFont, _dpiScale));
            }
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

            bool selected = (e.Index == tc.SelectedIndex);
            Rectangle r = e.Bounds;
            using (SolidBrush bg = new SolidBrush(selected ? CleanyPalette.Surface2 : CleanyPalette.Bg))
            {
                e.Graphics.FillRectangle(bg, r);
            }
            if (selected)
            {
                using (SolidBrush bar = new SolidBrush(CleanyPalette.Accent))
                {
                    e.Graphics.FillRectangle(bar, r.Left, r.Bottom - 2, r.Width, 2);
                }
            }
            TextRenderer.DrawText(
                e.Graphics,
                tc.TabPages[e.Index].Text,
                selected ? _tabActiveFont : _tabInactiveFont,
                r,
                selected ? CleanyPalette.Accent : CleanyPalette.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private void DisabledButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Enabled) return;

            Graphics g = e.Graphics;
            using (SolidBrush br = new SolidBrush(CleanyPalette.Surface))
            {
                g.FillRectangle(br, btn.ClientRectangle);
            }
            using (Pen pen = new Pen(CleanyPalette.Line, 1f))
            {
                g.DrawRectangle(pen, 0, 0, btn.Width - 1, btn.Height - 1);
            }
            TextRenderer.DrawText(
                g,
                btn.Text,
                btn.Font,
                btn.ClientRectangle,
                CleanyPalette.Faint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private void DarkCombo_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb == null) return;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool isComboEdit = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;

            Color bg = isComboEdit
                ? CleanyPalette.LogBg
                : (isSelected ? CleanyPalette.AccentSoftBg : CleanyPalette.Surface);
            Color fg = isComboEdit
                ? (cb.Enabled ? CleanyPalette.Text : CleanyPalette.Faint)
                : (isSelected ? CleanyPalette.Accent : CleanyPalette.Text);

            using (SolidBrush br = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(br, e.Bounds);
            }

            if (e.Index >= 0 && e.Index < cb.Items.Count)
            {
                string txt = cb.GetItemText(cb.Items[e.Index]);
                Rectangle textRect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 6), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    txt,
                    cb.Font,
                    textRect,
                    fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }
        }

        private void ApplySingle(Control c)
        {
            if (c == null || c.IsDisposed || _applying) return;
            _applying = true;
            try
            {
                if (c is Button)
                {
                    ApplyButton((Button)c);
                }
                else if (c is TextBox)
                {
                    TextBox tb = (TextBox)c;
                    tb.BackColor = CleanyPalette.LogBg;
                    tb.ForeColor = CleanyPalette.Text;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox)
                {
                    ComboBox cb = (ComboBox)c;
                    cb.BackColor = CleanyPalette.LogBg;
                    cb.ForeColor = CleanyPalette.Text;
                }
                else if (c is CheckBox || c is RadioButton)
                {
                    ButtonBase bb = (ButtonBase)c;
                    bb.BackColor = Color.Transparent;
                    bb.ForeColor = MapForeColor(bb.ForeColor, bb.Enabled);
                }
                else if (c is Label)
                {
                    Label lbl = (Label)c;
                    if (lbl.BackColor != Color.Transparent)
                    {
                        lbl.BackColor = MapBackColor(lbl.BackColor, true);
                    }
                    lbl.ForeColor = MapForeColor(lbl.ForeColor, lbl.Enabled);
                }
                else if (c is TabPage)
                {
                    TabPage tp = (TabPage)c;
                    tp.UseVisualStyleBackColor = false;
                    tp.BackColor = CleanyPalette.Bg;
                    tp.ForeColor = CleanyPalette.Text;
                }
                else if (c is TabControl)
                {
                    c.BackColor = CleanyPalette.Bg;
                    c.ForeColor = CleanyPalette.Text;
                }
                else if (c is ProgressBar)
                {
                    c.BackColor = CleanyPalette.Surface2;
                    c.ForeColor = CleanyPalette.Accent;
                }
                else if (c is Form || c is Panel || c is TableLayoutPanel || c is FlowLayoutPanel)
                {
                    if (c.BackColor != Color.Transparent)
                    {
                        bool isOfficeHeader = IsAccentBlue(c.BackColor) && (c is TableLayoutPanel || c is Panel) && c.Height >= 60;
                        c.BackColor = isOfficeHeader ? CleanyPalette.Surface : MapBackColor(c.BackColor, false);
                    }
                    c.ForeColor = CleanyPalette.Text;
                }
                else
                {
                    if (c.BackColor != Color.Transparent)
                    {
                        c.BackColor = MapBackColor(c.BackColor, false);
                    }
                    c.ForeColor = MapForeColor(c.ForeColor, c.Enabled);
                }
            }
            catch { }
            finally
            {
                _applying = false;
            }
        }

        private void ApplyButton(Button btn)
        {
            Color bg = btn.BackColor;
            bool isPrimary = IsAccentBlue(bg) || IsExact(bg, CleanyPalette.Accent) || IsExact(bg, CleanyPalette.AccentHover);

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = btn.Enabled ? Cursors.Hand : Cursors.Default;

            if (isPrimary)
            {
                if (btn.Enabled)
                {
                    btn.BackColor = CleanyPalette.Accent;
                    btn.ForeColor = CleanyPalette.Ink;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = CleanyPalette.AccentHover;
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0x58, 0xC9, 0x86);
                }
                else
                {
                    btn.BackColor = CleanyPalette.Surface;
                    btn.ForeColor = CleanyPalette.Faint;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = CleanyPalette.Line;
                }
            }
            else
            {
                btn.BackColor = btn.Enabled ? CleanyPalette.Surface2 : CleanyPalette.Surface;
                btn.ForeColor = btn.Enabled ? CleanyPalette.Text : CleanyPalette.Faint;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = btn.Enabled ? CleanyPalette.Border : CleanyPalette.Line;
                btn.FlatAppearance.MouseOverBackColor = CleanyPalette.Hover;
                btn.FlatAppearance.MouseDownBackColor = CleanyPalette.Border;
            }
        }

        private static Color MapBackColor(Color c, bool isLabel)
        {
            if (IsExact(c, CleanyPalette.Bg) ||
                IsExact(c, CleanyPalette.LogBg) ||
                IsExact(c, CleanyPalette.Surface) ||
                IsExact(c, CleanyPalette.Surface2) ||
                IsExact(c, CleanyPalette.Hover) ||
                IsExact(c, CleanyPalette.Line) ||
                IsExact(c, CleanyPalette.AccentSoftBg) ||
                IsExact(c, CleanyPalette.AccentCardBg))
            {
                return c;
            }

            if (IsVeryDark(c)) return CleanyPalette.LogBg;
            if (IsAccentBlue(c)) return isLabel ? Color.Transparent : CleanyPalette.Surface;
            if (c.R >= 200 && c.R <= 230 && c.G >= 205 && c.G <= 232 && c.B >= 215 && c.B <= 238) return CleanyPalette.Line;
            if (c.G > c.R + 6 && c.G >= 225 && c.B >= 220) return CleanyPalette.AccentSoftBg;
            if (c.B > c.R + 8 && c.R >= 220 && c.G >= 230) return CleanyPalette.AccentCardBg;
            if (c.R >= 252 && c.G >= 252 && c.B >= 252) return CleanyPalette.Surface;
            if (c.R >= 230 && c.G >= 230 && c.B >= 230) return CleanyPalette.Bg;
            return CleanyPalette.Surface;
        }

        private static Color MapForeColor(Color c, bool enabled)
        {
            if (!enabled) return CleanyPalette.Faint;

            if (IsExact(c, CleanyPalette.Text) ||
                IsExact(c, CleanyPalette.Muted) ||
                IsExact(c, CleanyPalette.Faint) ||
                IsExact(c, CleanyPalette.Accent) ||
                IsExact(c, CleanyPalette.Warn) ||
                IsExact(c, CleanyPalette.Danger) ||
                IsExact(c, CleanyPalette.Ink))
            {
                return c;
            }

            if (c.R >= 200 && c.G >= 100 && c.G <= 200 && c.B <= 80) return CleanyPalette.Warn;
            if (c.G > c.R + 25 && c.G > c.B + 15) return CleanyPalette.Accent;
            if (c.B > c.R + 40 && c.B >= 110) return CleanyPalette.Accent;
            if (c.R >= 200 && c.G >= 210 && c.B >= 220 && c.R < 252) return CleanyPalette.Muted;
            if (c.R >= 245 && c.G >= 245 && c.B >= 245) return CleanyPalette.Text;

            int lum = (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
            if (lum >= 82 && lum <= 145) return CleanyPalette.Muted;
            return CleanyPalette.Text;
        }

        private static bool IsExact(Color a, Color b) { return a.R == b.R && a.G == b.G && a.B == b.B; }
        private static bool IsVeryDark(Color c) { return c.R <= 40 && c.G <= 42 && c.B <= 48; }
        private static bool IsAccentBlue(Color c) { return c.B >= 165 && c.R <= 40 && c.G >= 85 && c.G <= 155; }

        // Repaints ComboBox border & dropdown arrow button in Cleany dark style
        private sealed class DarkComboSubClass : NativeWindow
        {
            private readonly ComboBox _cb;

            public DarkComboSubClass(ComboBox cb)
            {
                _cb = cb;
                _cb.HandleCreated += delegate { AssignHandle(_cb.Handle); };
                _cb.HandleDestroyed += delegate { ReleaseHandle(); };
                if (_cb.IsHandleCreated) AssignHandle(_cb.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == NativeMethods.WM_PAINT)
                {
                    IntPtr hdc = NativeMethods.GetWindowDC(_cb.Handle);
                    if (hdc != IntPtr.Zero)
                    {
                        try { PaintChrome(hdc); }
                        finally { NativeMethods.ReleaseDC(_cb.Handle, hdc); }
                    }
                }
                else if (m.Msg == NativeMethods.WM_PRINT || m.Msg == NativeMethods.WM_PRINTCLIENT)
                {
                    if (m.WParam != IntPtr.Zero) PaintChrome(m.WParam);
                }
            }

            private void PaintChrome(IntPtr hdc)
            {
                if (_cb.IsDisposed || _cb.Width <= 4 || _cb.Height <= 4) return;
                try
                {
                    using (Graphics g = Graphics.FromHdc(hdc))
                    {
                        int btnW = SystemInformation.VerticalScrollBarWidth;
                        Rectangle arrowRect = new Rectangle(_cb.Width - btnW - 1, 1, btnW, _cb.Height - 2);
                        using (SolidBrush br = new SolidBrush(CleanyPalette.Surface2))
                        {
                            g.FillRectangle(br, arrowRect);
                        }
                        using (Pen sep = new Pen(CleanyPalette.Border, 1f))
                        {
                            g.DrawLine(sep, arrowRect.Left, 1, arrowRect.Left, _cb.Height - 2);
                        }

                        float cx = arrowRect.Left + arrowRect.Width / 2f;
                        float cy = arrowRect.Top + arrowRect.Height / 2f;
                        using (Pen pen = new Pen(_cb.Enabled ? CleanyPalette.Muted : CleanyPalette.Faint, 1.5f))
                        {
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            g.DrawLine(pen, cx - 4f, cy - 1.5f, cx, cy + 2.5f);
                            g.DrawLine(pen, cx, cy + 2.5f, cx + 4f, cy - 1.5f);
                        }

                        using (Pen bdr = new Pen(CleanyPalette.Border, 1f))
                        {
                            g.DrawRectangle(bdr, 0, 0, _cb.Width - 1, _cb.Height - 1);
                        }
                    }
                }
                catch { }
            }
        }

        // Repaints WinForms ProgressBar in Cleany dark track (#222226) + mint (#6EDC9C) fill
        private sealed class DarkProgressSubClass : NativeWindow
        {
            private readonly ProgressBar _pb;
            private readonly float _dpiScale;

            public DarkProgressSubClass(ProgressBar pb, float dpiScale)
            {
                _pb = pb;
                _dpiScale = dpiScale;
                _pb.HandleCreated += delegate { AssignHandle(_pb.Handle); };
                _pb.HandleDestroyed += delegate { ReleaseHandle(); };
                if (_pb.IsHandleCreated) AssignHandle(_pb.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == NativeMethods.WM_ERASEBKGND)
                {
                    m.Result = (IntPtr)1;
                    return;
                }
                if (m.Msg == NativeMethods.WM_PAINT)
                {
                    base.WndProc(ref m);
                    IntPtr hdc = NativeMethods.GetWindowDC(_pb.Handle);
                    if (hdc != IntPtr.Zero)
                    {
                        try { PaintBar(hdc); }
                        finally { NativeMethods.ReleaseDC(_pb.Handle, hdc); }
                    }
                    return;
                }
                if (m.Msg == NativeMethods.WM_PRINT || m.Msg == NativeMethods.WM_PRINTCLIENT)
                {
                    base.WndProc(ref m);
                    if (m.WParam != IntPtr.Zero) PaintBar(m.WParam);
                    return;
                }
                base.WndProc(ref m);
            }

            private void PaintBar(IntPtr hdc)
            {
                if (_pb.IsDisposed || _pb.Width <= 4 || _pb.Height <= 4) return;
                try
                {
                    using (Graphics g = Graphics.FromHdc(hdc))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        Rectangle rect = new Rectangle(0, 0, _pb.Width, _pb.Height);
                        using (SolidBrush bg = new SolidBrush(CleanyPalette.Surface2))
                        {
                            g.FillRectangle(bg, rect);
                        }
                        using (Pen bdr = new Pen(CleanyPalette.Line, 1f))
                        {
                            g.DrawRectangle(bdr, 0, 0, _pb.Width - 1, _pb.Height - 1);
                        }

                        int range = Math.Max(1, _pb.Maximum - _pb.Minimum);
                        float frac = Math.Max(0f, Math.Min(1f, (float)(_pb.Value - _pb.Minimum) / range));
                        int fillW = (int)Math.Round((_pb.Width - 4) * frac);
                        if (_pb.Style == ProgressBarStyle.Marquee)
                        {
                            fillW = Math.Max(40, _pb.Width / 3);
                            using (SolidBrush ab = new SolidBrush(CleanyPalette.Accent))
                            using (GraphicsPath fp = CleanyPalette.RoundedRect(new RectangleF(2, 2, fillW, _pb.Height - 4), 3f * _dpiScale))
                            {
                                g.FillPath(ab, fp);
                            }
                        }
                        else if (fillW > 2)
                        {
                            using (SolidBrush ab = new SolidBrush(CleanyPalette.Accent))
                            using (GraphicsPath fp = CleanyPalette.RoundedRect(new RectangleF(2, 2, fillW, _pb.Height - 4), 3f * _dpiScale))
                            {
                                g.FillPath(ab, fp);
                            }
                        }
                    }
                }
                catch { }
            }
        }

        // Cleanly paints the unused TabControl header strip and covers native white 3D borders in Cleany #111113
        private sealed class DarkTabSubClass : NativeWindow
        {
            private readonly TabControl _tc;
            private readonly Font _activeFont;
            private readonly Font _inactiveFont;
            private readonly float _dpiScale;

            public DarkTabSubClass(TabControl tc, Font activeFont, Font inactiveFont, float dpiScale)
            {
                _tc = tc;
                _activeFont = activeFont;
                _inactiveFont = inactiveFont;
                _dpiScale = dpiScale;
                _tc.HandleCreated += delegate { AssignHandle(_tc.Handle); };
                _tc.HandleDestroyed += delegate { ReleaseHandle(); };
                if (_tc.IsHandleCreated) AssignHandle(_tc.Handle);
            }

            public void Invalidate()
            {
                if (_tc != null && !_tc.IsDisposed && _tc.IsHandleCreated) _tc.Invalidate();
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == NativeMethods.WM_ERASEBKGND)
                {
                    if (m.WParam != IntPtr.Zero)
                    {
                        using (Graphics g = Graphics.FromHdc(m.WParam))
                        using (SolidBrush br = new SolidBrush(CleanyPalette.Bg))
                        {
                            g.FillRectangle(br, 0, 0, _tc.Width, _tc.Height);
                        }
                        m.Result = (IntPtr)1;
                        return;
                    }
                }

                base.WndProc(ref m);

                if (m.Msg == NativeMethods.WM_PAINT)
                {
                    IntPtr hdc = NativeMethods.GetWindowDC(_tc.Handle);
                    if (hdc != IntPtr.Zero)
                    {
                        try { PaintChrome(hdc); }
                        finally { NativeMethods.ReleaseDC(_tc.Handle, hdc); }
                    }
                }
                else if (m.Msg == NativeMethods.WM_PRINT || m.Msg == NativeMethods.WM_PRINTCLIENT)
                {
                    if (m.WParam != IntPtr.Zero) PaintChrome(m.WParam);
                }
            }

            private void PaintChrome(IntPtr hdc)
            {
                if (_tc.IsDisposed || _tc.TabPages.Count == 0 || _tc.Width <= 10 || _tc.Height <= 10) return;
                try
                {
                    using (Graphics g = Graphics.FromHdc(hdc))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        Rectangle disp = _tc.DisplayRectangle;
                        int stripH = Math.Max(28, disp.Top);

                        // Fill entire top tab header strip with deep Cleany #111113
                        using (SolidBrush bg = new SolidBrush(CleanyPalette.Bg))
                        {
                            g.FillRectangle(bg, 0, 0, _tc.Width, stripH + 2);
                            // Cover left, right, and bottom native Win32 white borders
                            g.FillRectangle(bg, 0, stripH, Math.Max(4, disp.Left + 1), _tc.Height - stripH);
                            g.FillRectangle(bg, disp.Right - 1, stripH, Math.Max(4, _tc.Width - disp.Right + 2), _tc.Height - stripH);
                            g.FillRectangle(bg, 0, disp.Bottom - 1, _tc.Width, Math.Max(4, _tc.Height - disp.Bottom + 2));
                        }

                        // Subtle divider under tab strip (#27272B)
                        using (Pen line = new Pen(CleanyPalette.Line, 1f))
                        {
                            g.DrawLine(line, 0, stripH - 1, _tc.Width, stripH - 1);
                        }

                        // Draw each tab pill in crisp Cleany dark style matching native hit-rects!
                        for (int i = 0; i < _tc.TabPages.Count; i++)
                        {
                            Rectangle tr = _tc.GetTabRect(i);
                            Rectangle pill = new Rectangle(tr.X + 2, tr.Y + 3, Math.Max(10, tr.Width - 4), Math.Max(16, stripH - tr.Y - 6));
                            bool selected = (i == _tc.SelectedIndex);

                            Color fill = selected ? CleanyPalette.Surface2 : CleanyPalette.Surface;
                            Color bdr = selected ? CleanyPalette.Accent : CleanyPalette.Line;
                            Color fg = selected ? CleanyPalette.Accent : CleanyPalette.Muted;

                            using (GraphicsPath gp = CleanyPalette.RoundedRect(new RectangleF(pill.X, pill.Y, pill.Width - 1, pill.Height - 1), 6f * _dpiScale))
                            using (SolidBrush pbr = new SolidBrush(fill))
                            using (Pen ppen = new Pen(bdr, selected ? 1.25f : 1f))
                            {
                                g.FillPath(pbr, gp);
                                g.DrawPath(ppen, gp);
                            }

                            TextRenderer.DrawText(
                                g,
                                _tc.TabPages[i].Text,
                                selected ? _activeFont : _inactiveFont,
                                pill,
                                fg,
                                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                        }
                    }
                }
                catch { }
            }
        }
    }

    internal sealed class CombinedMainForm : Form
    {
        private const string WinResourceName = "PriexoCustomWinISOBuilder.exe";
        private const string OfficeResourceName = "PriexoOfficeCustomBuilder.exe";
        private const string WinTypeName = "PriexoCustomWinISOBuilder.MainForm";
        private const string OfficeTypeName = "OfficeCustomBuilder.MainForm";

        private readonly Form _winForm;
        private readonly Form _officeForm;
        private readonly Panel _titleBar;
        private readonly Panel _contentHost;
        private readonly CleanyPillNavBar _navBar;
        private readonly ChromeCaptionButton _btnMin;
        private readonly ChromeCaptionButton _btnMax;
        private readonly ChromeCaptionButton _btnClose;
        private readonly CleanyThemeAdapter _theme;
        private readonly string _uiFont;
        private readonly string _displayFont;
        private readonly float _dpiScale;
        private readonly int _titleBarHeight;
        private int _activeIndex = -1;

        public CombinedMainForm()
        {
            _dpiScale = GetDpiScale();
            _titleBarHeight = ScalePx(48);
            _uiFont = CleanyPalette.ResolveFontName("Segoe UI Variable Text", "Segoe UI");
            _displayFont = CleanyPalette.ResolveFontName("Segoe UI Variable Display", "Segoe UI");
            _theme = new CleanyThemeAdapter(_uiFont, _dpiScale);

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            Text = "Priexo Windows and Office Custom Builder";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = CleanyPalette.Bg;
            ForeColor = CleanyPalette.Text;
            Font = new Font(_uiFont, 9.5f, FontStyle.Regular);
            DoubleBuffered = true;
            Padding = new Padding(1);

            Icon = CleanyPalette.CreateBrandIcon();

            _winForm = LoadEmbeddedForm(WinResourceName, WinTypeName);
            _officeForm = LoadEmbeddedForm(OfficeResourceName, OfficeTypeName);

            _titleBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = _titleBarHeight,
                BackColor = CleanyPalette.Bg,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            _titleBar.Paint += TitleBar_Paint;
            _titleBar.MouseDown += TitleBar_MouseDown;
            _titleBar.DoubleClick += delegate { ToggleMaximize(); };

            _navBar = new CleanyPillNavBar(_uiFont, _dpiScale);
            _navBar.TabSelected += delegate(int idx) { SelectTab(idx); };

            int capW = ScalePx(46);
            int capH = _titleBarHeight - 1;
            _btnMin = new ChromeCaptionButton(CaptionKind.Minimize, capW, capH, _dpiScale);
            _btnMin.Click += delegate { WindowState = FormWindowState.Minimized; };

            _btnMax = new ChromeCaptionButton(CaptionKind.Maximize, capW, capH, _dpiScale);
            _btnMax.Click += delegate { ToggleMaximize(); };

            _btnClose = new ChromeCaptionButton(CaptionKind.Close, capW, capH, _dpiScale);
            _btnClose.Click += delegate { Close(); };

            _titleBar.Controls.Add(_navBar);
            _titleBar.Controls.Add(_btnMin);
            _titleBar.Controls.Add(_btnMax);
            _titleBar.Controls.Add(_btnClose);
            _titleBar.Resize += delegate { LayoutTitleBar(); };

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CleanyPalette.Bg,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            Controls.Add(_contentHost);
            Controls.Add(_titleBar);

            int contentW = Math.Max(920, Math.Max(_winForm.ClientSize.Width, _officeForm.ClientSize.Width) + 8);
            int contentH = Math.Max(724, Math.Max(_winForm.ClientSize.Height, _officeForm.ClientSize.Height));
            ClientSize = new Size(contentW + 2, contentH + _titleBarHeight + 2);
            MinimumSize = new Size(ScalePx(880), ScalePx(712));

            EmbedForm(_winForm);
            EmbedForm(_officeForm);

            _theme.Apply(_winForm);
            _theme.Apply(_officeForm);

            LayoutTitleBar();
            SelectTab(0);
            UpdateMaximizedBounds();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.ApplyDarkWindow(Handle);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.RefreshOverlays();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (WindowState != FormWindowState.Maximized)
            {
                using (Pen pen = new Pen(CleanyPalette.Border, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Padding target = (WindowState == FormWindowState.Maximized) ? Padding.Empty : new Padding(1);
            if (Padding != target) Padding = target;
            if (_btnMax != null) _btnMax.IsMaximized = (WindowState == FormWindowState.Maximized);
            if (_theme != null) _theme.RefreshOverlays();
            Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_NCHITTEST && WindowState != FormWindowState.Maximized)
            {
                base.WndProc(ref m);
                if (m.Result.ToInt32() == NativeMethods.HTCLIENT)
                {
                    Point screenPt = new Point(m.LParam.ToInt32() & 0xFFFF, (m.LParam.ToInt32() >> 16) & 0xFFFF);
                    Point pt = PointToClient(screenPt);
                    int grip = ScalePx(6);
                    bool left = pt.X <= grip;
                    bool right = pt.X >= ClientSize.Width - grip;
                    bool top = pt.Y <= grip;
                    bool bottom = pt.Y >= ClientSize.Height - grip;

                    if (top && left) m.Result = (IntPtr)NativeMethods.HTTOPLEFT;
                    else if (top && right) m.Result = (IntPtr)NativeMethods.HTTOPRIGHT;
                    else if (bottom && left) m.Result = (IntPtr)NativeMethods.HTBOTTOMLEFT;
                    else if (bottom && right) m.Result = (IntPtr)NativeMethods.HTBOTTOMRIGHT;
                    else if (left) m.Result = (IntPtr)NativeMethods.HTLEFT;
                    else if (right) m.Result = (IntPtr)NativeMethods.HTRIGHT;
                    else if (top) m.Result = (IntPtr)NativeMethods.HTTOP;
                    else if (bottom) m.Result = (IntPtr)NativeMethods.HTBOTTOM;
                }
                return;
            }
            base.WndProc(ref m);
        }

        private void UpdateMaximizedBounds()
        {
            MaximizedBounds = Screen.FromControl(this).WorkingArea;
        }

        private void ToggleMaximize()
        {
            UpdateMaximizedBounds();
            WindowState = (WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 1)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
            }
        }

        private void LayoutTitleBar()
        {
            int w = _titleBar.ClientSize.Width;
            int h = _titleBar.ClientSize.Height - 1;
            int capW = _btnClose.Width;

            _btnClose.SetBounds(w - capW, 0, capW, h);
            _btnMax.SetBounds(w - capW * 2, 0, capW, h);
            _btnMin.SetBounds(w - capW * 3, 0, capW, h);

            int navW = _navBar.PreferredWidth;
            int navH = _navBar.PreferredHeight;
            int rightLimit = w - capW * 3 - ScalePx(12);
            int minLeft = ScalePx(290);
            int navX = Math.Max(minLeft, (w - navW) / 2);
            if (navX + navW > rightLimit)
            {
                navX = Math.Max(ScalePx(180), rightLimit - navW);
            }
            _navBar.SetBounds(navX, (h - navH) / 2, navW, navH);
        }

        private void TitleBar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int h = _titleBar.ClientSize.Height;

            using (Pen pen = new Pen(CleanyPalette.Line, 1f))
            {
                g.DrawLine(pen, 0, h - 1, _titleBar.ClientSize.Width, h - 1);
            }

            int padL = ScalePx(14);
            int badgeSz = ScalePx(26);
            int badgeY = (h - 1 - badgeSz) / 2;
            RectangleF badgeRect = new RectangleF(padL, badgeY, badgeSz, badgeSz);
            using (GraphicsPath bp = CleanyPalette.RoundedRect(badgeRect, ScalePx(7)))
            using (SolidBrush br = new SolidBrush(CleanyPalette.AccentSoftBg))
            using (Pen pen = new Pen(Color.FromArgb(90, CleanyPalette.Accent), 1f))
            {
                g.FillPath(br, bp);
                g.DrawPath(pen, bp);
            }

            float mPad = ScalePx(6);
            float cell = (badgeSz - mPad * 2f - 2f) / 2f;
            float cx = padL + mPad;
            float cy = badgeY + mPad;
            using (SolidBrush bMint = new SolidBrush(CleanyPalette.Accent))
            using (SolidBrush bPink = new SolidBrush(CleanyPalette.NavActiveBg))
            {
                g.FillRectangle(bMint, cx, cy, cell, cell);
                g.FillRectangle(bMint, cx + cell + 2f, cy, cell, cell);
                g.FillRectangle(bMint, cx, cy + cell + 2f, cell, cell);
                g.FillRectangle(bPink, cx + cell + 2f, cy + cell + 2f, cell, cell);
            }

            int textX = padL + badgeSz + ScalePx(10);
            string title = "Priexo Builder";
            using (Font fTitle = new Font(_displayFont, 10.5f, FontStyle.Bold))
            {
                Size tSz = TextRenderer.MeasureText(g, title, fTitle, Size.Empty, TextFormatFlags.NoPadding);
                Rectangle tRect = new Rectangle(textX, 0, tSz.Width + 6, h - 1);
                TextRenderer.DrawText(
                    g,
                    title,
                    fTitle,
                    tRect,
                    CleanyPalette.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                textX += tSz.Width + ScalePx(10);
            }

            using (Font fBadge = new Font(_uiFont, 7.2f, FontStyle.Bold))
            {
                string badgeText = "ADMIN";
                Size bSz = TextRenderer.MeasureText(g, badgeText, fBadge, Size.Empty, TextFormatFlags.NoPadding);
                int bw = bSz.Width + ScalePx(12);
                int bh = ScalePx(18);
                int by = (h - 1 - bh) / 2;
                RectangleF brRect = new RectangleF(textX, by, bw, bh);
                using (GraphicsPath ap = CleanyPalette.RoundedRect(brRect, ScalePx(6)))
                using (SolidBrush ab = new SolidBrush(CleanyPalette.AccentSoftBg))
                using (Pen apen = new Pen(Color.FromArgb(80, CleanyPalette.Accent), 1f))
                {
                    g.FillPath(ab, ap);
                    g.DrawPath(apen, ap);
                }
                TextRenderer.DrawText(
                    g,
                    badgeText,
                    fBadge,
                    Rectangle.Round(brRect),
                    CleanyPalette.Accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
        }

        private float GetDpiScale()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) { return g.DpiX / 96f; }
            }
            catch { return 1f; }
        }

        private int ScalePx(int px) { return (int)Math.Round(px * _dpiScale); }

        private static Form LoadEmbeddedForm(string resourceName, string typeName)
        {
            Assembly host = Assembly.GetExecutingAssembly();
            byte[] data;
            using (Stream stream = host.GetManifestResourceStream(resourceName))
            {
                if (stream == null) throw new InvalidOperationException("Embedded resource not found: " + resourceName);
                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    data = ms.ToArray();
                }
            }

            Assembly asm = Assembly.Load(data);
            Type formType = asm.GetType(typeName, true);
            return (Form)Activator.CreateInstance(formType, true);
        }

        private void EmbedForm(Form child)
        {
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.ShowInTaskbar = false;
            child.Dock = DockStyle.Fill;
            child.Margin = Padding.Empty;
            child.Visible = false;
            _contentHost.Controls.Add(child);
            child.Show();
            child.Visible = false;
        }

        private void SelectTab(int index)
        {
            if (_activeIndex == index) return;
            _activeIndex = index;

            bool showWin = (index == 0);
            _navBar.SelectedIndex = index;

            _contentHost.SuspendLayout();
            _winForm.Visible = showWin;
            _officeForm.Visible = !showWin;
            if (showWin) _winForm.BringToFront();
            else
            {
                _officeForm.BringToFront();
                _theme.RefreshOverlays();
            }
            _contentHost.ResumeLayout(true);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab) || keyData == (Keys.Control | Keys.Shift | Keys.Tab))
            {
                SelectTab(_activeIndex == 0 ? 1 : 0);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!e.Cancel && InvokeChildFormClosing(_winForm, e.CloseReason))
            {
                e.Cancel = true;
                return;
            }
            if (!e.Cancel && InvokeChildFormClosing(_officeForm, e.CloseReason))
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        private static bool InvokeChildFormClosing(Form child, CloseReason reason)
        {
            if (child == null || child.IsDisposed) return false;
            MethodInfo method = typeof(Form).GetMethod("OnFormClosing", BindingFlags.Instance | BindingFlags.NonPublic);
            if (method == null) return false;

            FormClosingEventArgs args = new FormClosingEventArgs(reason, false);
            method.Invoke(child, new object[] { args });
            return args.Cancel;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_winForm != null && !_winForm.IsDisposed) _winForm.Dispose();
                if (_officeForm != null && !_officeForm.IsDisposed) _officeForm.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class CleanyPillNavBar : Control
        {
            private readonly string[] _labels = new[] { "Custom Windows Builder", "Office Custom Builder" };
            private readonly Font _font;
            private readonly float _dpiScale;
            private int _selectedIndex;
            private int _hoverIndex = -1;

            public event Action<int> TabSelected;

            public int SelectedIndex
            {
                get { return _selectedIndex; }
                set { if (_selectedIndex != value) { _selectedIndex = value; Invalidate(); } }
            }

            public int PreferredWidth { get; private set; }
            public int PreferredHeight { get; private set; }

            public CleanyPillNavBar(string fontName, float dpiScale)
            {
                _dpiScale = dpiScale;
                _font = new Font(fontName, 9.2f, FontStyle.Bold);

                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.Selectable,
                    true);
                Cursor = Cursors.Hand;
                BackColor = CleanyPalette.Bg;

                int padOuter = S(3);
                int gap = S(4);
                PreferredWidth = padOuter * 2 + MeasurePillWidth(_labels[0]) + gap + MeasurePillWidth(_labels[1]);
                PreferredHeight = S(34);
                Size = new Size(PreferredWidth, PreferredHeight);
            }

            private int S(int px) { return (int)Math.Round(px * _dpiScale); }

            private int MeasurePillWidth(string text)
            {
                return TextRenderer.MeasureText(text, _font).Width + S(26);
            }

            private Rectangle GetPillRect(int idx)
            {
                int padOuter = S(3);
                int gap = S(4);
                int w0 = MeasurePillWidth(_labels[0]);
                int w1 = MeasurePillWidth(_labels[1]);
                int h = Height - padOuter * 2;
                return idx == 0
                    ? new Rectangle(padOuter, padOuter, w0, h)
                    : new Rectangle(padOuter + w0 + gap, padOuter, w1, h);
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                int hit = GetPillRect(0).Contains(e.Location) ? 0 : (GetPillRect(1).Contains(e.Location) ? 1 : -1);
                if (hit != _hoverIndex) { _hoverIndex = hit; Invalidate(); }
                base.OnMouseMove(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                if (_hoverIndex != -1) { _hoverIndex = -1; Invalidate(); }
                base.OnMouseLeave(e);
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    int hit = GetPillRect(0).Contains(e.Location) ? 0 : (GetPillRect(1).Contains(e.Location) ? 1 : -1);
                    if (hit >= 0)
                    {
                        _selectedIndex = hit;
                        Invalidate();
                        Action<int> handler = TabSelected;
                        if (handler != null) handler(hit);
                    }
                }
                base.OnMouseDown(e);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(CleanyPalette.Bg);

                using (GraphicsPath track = CleanyPalette.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), S(10)))
                using (SolidBrush br = new SolidBrush(CleanyPalette.Surface))
                using (Pen pen = new Pen(CleanyPalette.Line, 1f))
                {
                    g.FillPath(br, track);
                    g.DrawPath(pen, track);
                }

                for (int i = 0; i < _labels.Length; i++)
                {
                    Rectangle r = GetPillRect(i);
                    bool active = (i == _selectedIndex);
                    bool hovered = (i == _hoverIndex);

                    Color bg = active
                        ? (hovered ? CleanyPalette.NavActiveHoverBg : CleanyPalette.NavActiveBg)
                        : (hovered ? CleanyPalette.NavInactiveHoverBg : CleanyPalette.NavInactiveBg);
                    Color bdr = active
                        ? (hovered ? CleanyPalette.NavActiveHoverBdr : CleanyPalette.NavActiveBorder)
                        : (hovered ? CleanyPalette.NavInactiveHoverBdr : CleanyPalette.NavInactiveBorder);
                    Color fg = active ? Color.White : CleanyPalette.Ink;

                    using (GraphicsPath pill = CleanyPalette.RoundedRect(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), S(8)))
                    using (SolidBrush pbr = new SolidBrush(bg))
                    using (Pen ppen = new Pen(bdr, 1f))
                    {
                        g.FillPath(pbr, pill);
                        g.DrawPath(ppen, pill);
                    }

                    TextRenderer.DrawText(
                        g,
                        _labels[i],
                        _font,
                        r,
                        fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) _font.Dispose();
                base.Dispose(disposing);
            }
        }

        private enum CaptionKind { Minimize, Maximize, Close }

        private sealed class ChromeCaptionButton : Control
        {
            private readonly CaptionKind _kind;
            private readonly float _dpiScale;
            private bool _hovered;
            public bool IsMaximized { get; set; }

            public ChromeCaptionButton(CaptionKind kind, int width, int height, float dpiScale)
            {
                _kind = kind;
                _dpiScale = dpiScale;
                Size = new Size(width, height);
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
                Cursor = Cursors.Hand;
                BackColor = CleanyPalette.Bg;
            }

            protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = CleanyPalette.Bg;
                Color fg = CleanyPalette.Muted;
                if (_hovered)
                {
                    if (_kind == CaptionKind.Close) { bg = CleanyPalette.CloseHover; fg = Color.White; }
                    else { bg = Color.FromArgb(0x23, 0x23, 0x28); fg = CleanyPalette.Text; }
                }

                using (SolidBrush br = new SolidBrush(bg)) { g.FillRectangle(br, ClientRectangle); }

                float cx = Width / 2f;
                float cy = Height / 2f;
                float r = 5f * _dpiScale;

                using (Pen pen = new Pen(fg, 1.25f))
                {
                    if (_kind == CaptionKind.Minimize)
                    {
                        g.DrawLine(pen, cx - r, cy + 0.5f, cx + r, cy + 0.5f);
                    }
                    else if (_kind == CaptionKind.Maximize)
                    {
                        if (IsMaximized)
                        {
                            float d = r * 0.85f;
                            g.DrawRectangle(pen, cx - d + 2f, cy - d - 1.5f, d * 1.8f, d * 1.8f);
                            using (SolidBrush cover = new SolidBrush(bg))
                            {
                                g.FillRectangle(cover, cx - d - 1f, cy - d + 1.5f, d * 1.8f, d * 1.8f);
                            }
                            g.DrawRectangle(pen, cx - d - 1f, cy - d + 1.5f, d * 1.8f, d * 1.8f);
                        }
                        else
                        {
                            g.DrawRectangle(pen, cx - r, cy - r, r * 2f, r * 2f);
                        }
                    }
                    else
                    {
                        g.DrawLine(pen, cx - r, cy - r, cx + r, cy + r);
                        g.DrawLine(pen, cx + r, cy - r, cx - r, cy + r);
                    }
                }
            }
        }
    }
}
