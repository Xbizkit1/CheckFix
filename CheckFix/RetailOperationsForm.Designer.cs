using System.Drawing;
using System.Windows.Forms;

namespace CheckFix;

partial class RetailOperationsForm
{
    private Panel topPanel = null!;
    private Label brandLabel = null!;
    private Label pageTitle = null!;
    private Label pageDescription = null!;

    private void InitializeComponent()
    {
        topPanel = new Panel(); brandLabel = new Label(); pageTitle = new Label(); pageDescription = new Label(); tabs = new TabControl();
        topPanel.SuspendLayout(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; BackColor = NeumorphicTheme.Canvas; ClientSize = new Size(1280, 820); MinimumSize = new Size(1000, 680);
        Font = new Font("Segoe UI", 9F); StartPosition = FormStartPosition.CenterScreen; Text = "Retail and repair operations | CheckFix";
        topPanel.BackColor = NeumorphicTheme.Canvas; topPanel.Dock = DockStyle.Top; topPanel.Height = 112; topPanel.Padding = new Padding(26, 14, 26, 8);
        brandLabel.AutoSize = true; brandLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); brandLabel.ForeColor = Color.FromArgb(64, 112, 167); brandLabel.Location = new Point(29, 12); brandLabel.Text = "CHECKFIX  /  WORKSPACE";
        pageTitle.AutoSize = true; pageTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold); pageTitle.ForeColor = NeumorphicTheme.Ink; pageTitle.Location = new Point(27, 32); pageTitle.Text = "Retail and repair operations";
        pageDescription.AutoSize = true; pageDescription.Font = new Font("Segoe UI", 9F); pageDescription.ForeColor = NeumorphicTheme.Muted; pageDescription.Location = new Point(30, 75); pageDescription.Text = "Sales, trade-ins, customer devices, repair tickets, inventory and reporting.";
        topPanel.Controls.AddRange(new Control[] { brandLabel, pageTitle, pageDescription });
        tabs.Dock = DockStyle.Fill; tabs.Padding = new Point(14, 6); tabs.Name = "operationsTabs";
        // Preview tabs and cards are designer-visible. Runtime replaces these preview pages with role-specific live modules.
        foreach (string name in new[] { "POS sales", "Buybacks", "Repair tickets", "Customers and devices", "Suppliers and stock", "Dashboard and reports" })
        {
            TabPage page = new(name) { BackColor = NeumorphicTheme.Canvas, Padding = new Padding(14) };
            NeumorphicPanel card = new() { Location = new Point(18, 18), Size = new Size(720, 150), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Label heading = new() { Text = name, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = NeumorphicTheme.Ink, Location = new Point(20, 18), AutoSize = true };
            Label hint = new() { Text = "Role-based CheckFix workspace", ForeColor = NeumorphicTheme.Muted, Location = new Point(22, 52), AutoSize = true };
            NeumorphicButton sample = new() { Text = "Create / process record", Location = new Point(22, 88), Size = new Size(200, 38) };
            card.Controls.AddRange(new Control[] { heading, hint, sample }); page.Controls.Add(card); tabs.TabPages.Add(page);
        }
        Controls.Add(tabs); Controls.Add(topPanel); topPanel.ResumeLayout(false); topPanel.PerformLayout(); ResumeLayout(false);
    }
}
