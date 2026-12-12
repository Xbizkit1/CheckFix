#nullable disable
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckFix
{
    public static class NeumorphicTheme
    {
        public static readonly Color Canvas = Color.FromArgb(243, 246, 250);
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);
        public static readonly Color Ink = Color.FromArgb(29, 45, 67);
        public static readonly Color Muted = Color.FromArgb(105, 121, 142);
        private static readonly Color Shadow = Color.FromArgb(213, 221, 231);
        private static readonly Color Highlight = Color.FromArgb(255, 255, 255);

        public static void Apply(Control root)
        {
            root.BackColor = Canvas;
            root.ForeColor = Ink;
            root.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ApplyChildren(root);
        }

        private static void ApplyChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.ForeColor = Ink;
                if (control is Label)
                {
                    control.BackColor = Color.Transparent;
                    if (control.Font.Bold || control.Font.Size >= 12F) control.ForeColor = Ink;
                    else control.ForeColor = Muted;
                }
                else if (control is DataGridView grid)
                {
                    grid.BackgroundColor = Surface;
                    grid.GridColor = Color.FromArgb(216, 223, 233);
                    grid.BorderStyle = BorderStyle.None;
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Canvas;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Canvas;
                    grid.DefaultCellStyle.BackColor = Surface;
                    grid.DefaultCellStyle.ForeColor = Ink;
                    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 226, 243);
                    grid.DefaultCellStyle.SelectionForeColor = Ink;
                    grid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
                    grid.ColumnHeadersHeight = Math.Max(grid.ColumnHeadersHeight, 38);
                    grid.RowTemplate.Height = Math.Max(grid.RowTemplate.Height, 32);
                    grid.RowHeadersVisible = false;
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = Surface;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.ForeColor = Ink;
                    textBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
                }
                else if (control is ComboBox combo)
                {
                    combo.BackColor = Surface;
                    combo.ForeColor = Ink;
                    combo.FlatStyle = FlatStyle.Flat;
                }
                else if (control is Button button)
                {
                    button.BackColor = Surface;
                    button.ForeColor = Ink;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.UseVisualStyleBackColor = false;
                    button.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                    if (button is not NeumorphicButton && button.Tag?.ToString() != "neu-painted")
                    {
                        button.Tag = "neu-painted";
                        button.Paint += PaintButtonSurface;
                    }
                }
                else if (control is NumericUpDown numeric)
                {
                    numeric.BackColor = Surface; numeric.ForeColor = Ink; numeric.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is DateTimePicker datePicker)
                {
                    datePicker.CalendarMonthBackground = Surface; datePicker.CalendarForeColor = Ink; datePicker.CalendarTitleBackColor = Color.FromArgb(224,232,243);
                }
                else if (control is CheckBox checkBox)
                {
                    checkBox.ForeColor = Ink; checkBox.BackColor = Color.Transparent; checkBox.FlatStyle = FlatStyle.Flat;
                }
                else if (control is GroupBox groupBox)
                {
                    groupBox.ForeColor = Ink; groupBox.BackColor = Canvas; groupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                }
                else if (control is RichTextBox richText)
                {
                    richText.BackColor = Surface; richText.ForeColor = Ink; richText.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is TabControl tabControl)
                {
                    tabControl.DrawMode = TabDrawMode.OwnerDrawFixed; tabControl.ItemSize = new Size(150, 36); tabControl.SizeMode = TabSizeMode.Fixed;
                    tabControl.DrawItem -= DrawTab; tabControl.DrawItem += DrawTab;
                }
                else if (control is NeumorphicPanel neumorphicPanel)
                {
                    if (neumorphicPanel.BackColor == Color.Empty) neumorphicPanel.BackColor = Surface;
                }
                else if (control is TabPage)
                {
                    control.BackColor = Canvas;
                }
                ApplyChildren(control);
            }
        }

        private static void DrawTab(object sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabs || e.Index < 0) return;
            bool selected = e.Index == tabs.SelectedIndex;
            Rectangle r = e.Bounds;
            Color fill = selected ? Surface : Canvas;
            using var brush = new SolidBrush(fill);
            using var shadow = new Pen(selected ? Shadow : Color.FromArgb(227,232,239), 2F);
            using var light = new Pen(Color.White, 2F);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle face = Rectangle.Inflate(r, -4, -4);
            using var path = Rounded(face, 8);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(light, path);
            Rectangle bottom = new(face.X + 2, face.Bottom - 1, Math.Max(1, face.Width - 3), 1);
            e.Graphics.DrawLine(shadow, bottom.Left, bottom.Top, bottom.Right, bottom.Bottom);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, new Font("Segoe UI", 9F, selected ? FontStyle.Bold : FontStyle.Regular), face, selected ? Ink : Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static void PaintButtonSurface(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            DrawButton(e.Graphics, button.ClientRectangle, button.BackColor, button.ForeColor, button.Text, button.Font, button.TextAlign, button.Enabled, button.Focused);
        }

        internal static void DrawButton(Graphics graphics, Rectangle bounds, Color fill, Color foreground, string text, Font font, ContentAlignment alignment, bool enabled, bool focused)
        {
            if (bounds.Width < 20 || bounds.Height < 20) return;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(fill);
            Rectangle face = Rectangle.Inflate(bounds, -6, -6);
            Rectangle dark = new Rectangle(face.X + 3, face.Y + 3, face.Width, face.Height);
            Rectangle light = new Rectangle(face.X - 2, face.Y - 2, face.Width, face.Height);
            using (GraphicsPath darkPath = Rounded(dark, 10))
            using (GraphicsPath lightPath = Rounded(light, 10))
            using (GraphicsPath facePath = Rounded(face, 10))
            using (Pen shadowPen = new Pen(Shadow, 3F))
            using (Pen lightPen = new Pen(Highlight, 3F))
            using (SolidBrush faceBrush = new SolidBrush(fill))
            {
                graphics.DrawPath(shadowPen, darkPath);
                graphics.DrawPath(lightPen, lightPath);
                graphics.FillPath(faceBrush, facePath);
                TextRenderer.DrawText(graphics, text, font, face, enabled ? foreground : Muted, ToTextFormat(alignment) | TextFormatFlags.EndEllipsis);
                if (focused) using (Pen focusPen = new Pen(Color.FromArgb(130, 156, 194), 1F)) graphics.DrawPath(focusPen, facePath);
            }
        }

        internal static GraphicsPath Rounded(Rectangle rectangle, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rectangle.X, rectangle.Y, d, d, 180, 90);
            path.AddArc(rectangle.Right - d, rectangle.Y, d, d, 270, 90);
            path.AddArc(rectangle.Right - d, rectangle.Bottom - d, d, d, 0, 90);
            path.AddArc(rectangle.X, rectangle.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static TextFormatFlags ToTextFormat(ContentAlignment alignment)
        {
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
            if (alignment.ToString().Contains("Left")) flags = (flags & ~TextFormatFlags.HorizontalCenter) | TextFormatFlags.Left;
            if (alignment.ToString().Contains("Right")) flags = (flags & ~TextFormatFlags.HorizontalCenter) | TextFormatFlags.Right;
            if (alignment.ToString().Contains("Top")) flags = (flags & ~TextFormatFlags.VerticalCenter) | TextFormatFlags.Top;
            if (alignment.ToString().Contains("Bottom")) flags = (flags & ~TextFormatFlags.VerticalCenter) | TextFormatFlags.Bottom;
            return flags;
        }
    }

    public sealed class NeumorphicButton : Button
    {
        public NeumorphicButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = NeumorphicTheme.Surface;
            ForeColor = NeumorphicTheme.Ink;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Tag?.ToString()?.StartsWith("nav-", StringComparison.Ordinal) == true)
            {
                NavigationButtonPainter.Draw(e.Graphics, ClientRectangle, BackColor, ForeColor, Text, Font, Enabled,
                    Tag.ToString() == "nav-active", Focused);
                return;
            }
            NeumorphicTheme.DrawButton(e.Graphics, ClientRectangle, BackColor, ForeColor, Text, Font, TextAlign, Enabled, Focused);
        }
    }

    internal static class NavigationButtonPainter
    {
        internal static void Draw(Graphics graphics, Rectangle bounds, Color background, Color foreground,
            string text, Font font, bool enabled, bool active, bool focused)
        {
            if (bounds.Width < 20 || bounds.Height < 20) return;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(background);
            Rectangle face = Rectangle.Inflate(bounds, -2, -2);
            if (active)
            {
                using GraphicsPath path = NeumorphicTheme.Rounded(face, 8);
                using SolidBrush fill = new SolidBrush(background);
                graphics.FillPath(fill, path);
                using SolidBrush accent = new SolidBrush(Color.FromArgb(61, 121, 194));
                graphics.FillRectangle(accent, face.X + 1, face.Y + 7, 3, face.Height - 14);
            }
            else if (focused)
            {
                using GraphicsPath path = NeumorphicTheme.Rounded(face, 8);
                using Pen focus = new Pen(Color.FromArgb(128, 176, 229), 1F);
                graphics.DrawPath(focus, path);
            }

            Rectangle textBounds = Rectangle.Inflate(face, -12, 0);
            TextRenderer.DrawText(graphics, text, font, textBounds, enabled ? foreground : NeumorphicTheme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    public sealed class NeumorphicPanel : Panel
    {
        public NeumorphicPanel()
        {
            BackColor = NeumorphicTheme.Surface;
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(NeumorphicTheme.Canvas);
            Rectangle face = Rectangle.Inflate(ClientRectangle, -8, -8);
            Rectangle dark = new Rectangle(face.X + 3, face.Y + 3, face.Width, face.Height);
            Rectangle light = new Rectangle(face.X - 2, face.Y - 2, face.Width, face.Height);
            using (GraphicsPath darkPath = NeumorphicTheme.Rounded(dark, 16))
            using (GraphicsPath lightPath = NeumorphicTheme.Rounded(light, 16))
            using (GraphicsPath facePath = NeumorphicTheme.Rounded(face, 16))
            using (Pen darkPen = new Pen(Color.FromArgb(195, 204, 218), 4F))
            using (Pen lightPen = new Pen(Color.White, 4F))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.DrawPath(darkPen, darkPath);
                e.Graphics.DrawPath(lightPen, lightPath);
                e.Graphics.FillPath(brush, facePath);
            }
            base.OnPaint(e);
        }
    }
}
