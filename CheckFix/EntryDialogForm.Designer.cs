using System.Drawing;
using System.Windows.Forms;

namespace CheckFix;

partial class EntryDialogForm
{
    private Panel headerPanel = null!;
    private Label brandLabel = null!;
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
    private NeumorphicPanel cardPanel = null!;
    private FlowLayoutPanel fieldsPanel = null!;
    private NeumorphicButton saveButton = null!;
    private NeumorphicButton cancelButton = null!;

    private void InitializeComponent()
    {
        headerPanel = new Panel(); brandLabel = new Label(); titleLabel = new Label(); descriptionLabel = new Label();
        cardPanel = new NeumorphicPanel(); fieldsPanel = new FlowLayoutPanel(); saveButton = new NeumorphicButton(); cancelButton = new NeumorphicButton();
        headerPanel.SuspendLayout(); cardPanel.SuspendLayout(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; BackColor = NeumorphicTheme.Canvas; ClientSize = new Size(760, 790); MinimumSize = new Size(700, 620);
        Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimizeBox = false; StartPosition = FormStartPosition.CenterParent; Text = "CheckFix entry form";
        headerPanel.BackColor = NeumorphicTheme.Canvas; headerPanel.Dock = DockStyle.Top; headerPanel.Height = 124; headerPanel.Padding = new Padding(28, 18, 28, 10);
        brandLabel.AutoSize = true; brandLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); brandLabel.ForeColor = Color.FromArgb(64, 112, 167); brandLabel.Location = new Point(30, 14); brandLabel.Text = "CHECKFIX  /  WORKSPACE";
<<<<<<< HEAD
        titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold); titleLabel.ForeColor = NeumorphicTheme.Ink; titleLabel.Location = new Point(28, 36); titleLabel.Text = "POS sale details";
        descriptionLabel.AutoSize = true; descriptionLabel.Font = new Font("Segoe UI", 9F); descriptionLabel.ForeColor = NeumorphicTheme.Muted; descriptionLabel.Location = new Point(31, 78); descriptionLabel.Text = "Shared data-entry layout used for sales, customer records, inventory, and repair workflows.";
        headerPanel.Controls.AddRange(new Control[] { brandLabel, titleLabel, descriptionLabel });
        cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; cardPanel.BackColor = NeumorphicTheme.Surface; cardPanel.Location = new Point(22, 140); cardPanel.Size = new Size(716, 578); cardPanel.Padding = new Padding(18);
        fieldsPanel.AutoScroll = true; fieldsPanel.BackColor = NeumorphicTheme.Surface; fieldsPanel.Dock = DockStyle.Fill; fieldsPanel.FlowDirection = FlowDirection.TopDown; fieldsPanel.WrapContents = false; fieldsPanel.Padding = new Padding(8);
        // The runtime configures this shared dialog for each workflow; the designer shows a representative POS form.
        AddPreviewField("Customer", PreviewChoice("CUS-001 — Morgan Lee"));
        AddPreviewField("Product", PreviewChoice("CPU-1002 — AMD Ryzen 5 7600"));
        AddPreviewField("Quantity", new NumericUpDown { Width = 550, Minimum = 1, Maximum = 20, Value = 1, ThousandsSeparator = true });
        AddPreviewField("Serial number", new TextBox { Width = 550, BorderStyle = BorderStyle.FixedSingle, Text = "DEMO-CPU-1002" });
        AddPreviewField("Payment method", PreviewChoice("Cash"));
        AddPreviewField("Sale note", new TextBox { Width = 550, Height = 50, Multiline = true, BorderStyle = BorderStyle.FixedSingle, ScrollBars = ScrollBars.Vertical });
        cardPanel.Controls.Add(fieldsPanel);
        saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; saveButton.Text = "Save record"; saveButton.DialogResult = DialogResult.None; saveButton.Location = new Point(500, 735); saveButton.Size = new Size(112, 38);
        cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel; cancelButton.Location = new Point(624, 735); cancelButton.Size = new Size(112, 38);
        Controls.AddRange(new Control[] { headerPanel, cardPanel, saveButton, cancelButton }); AcceptButton = saveButton; CancelButton = cancelButton;
        Resize += EntryDialogForm_Resize;
=======
        titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold); titleLabel.ForeColor = NeumorphicTheme.Ink; titleLabel.Location = new Point(28, 36); titleLabel.Text = "Register customer device";
        descriptionLabel.AutoSize = true; descriptionLabel.Font = new Font("Segoe UI", 9F); descriptionLabel.ForeColor = NeumorphicTheme.Muted; descriptionLabel.Location = new Point(31, 78); descriptionLabel.Text = "Add identifying details so this device can be linked to customer service history.";
        headerPanel.Controls.AddRange(new Control[] { brandLabel, titleLabel, descriptionLabel });
        cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; cardPanel.BackColor = NeumorphicTheme.Surface; cardPanel.Location = new Point(22, 140); cardPanel.Size = new Size(716, 578); cardPanel.Padding = new Padding(18);
        fieldsPanel.AutoScroll = true; fieldsPanel.BackColor = NeumorphicTheme.Surface; fieldsPanel.Dock = DockStyle.Fill; fieldsPanel.FlowDirection = FlowDirection.TopDown; fieldsPanel.WrapContents = false; fieldsPanel.Padding = new Padding(8);
        // Designer preview mirrors the shared customer-device entry screen. Runtime replaces it with each workflow's fields.
        AddPreviewField("Customer", PreviewChoice("CUS-TEAM-1001 — Morgan Lee"));
        AddPreviewField("Device type", PreviewChoice("Desktop PC"));
        AddPreviewField("Make", new TextBox { Width = 550, BorderStyle = BorderStyle.FixedSingle });
        AddPreviewField("Model", new TextBox { Width = 550, BorderStyle = BorderStyle.FixedSingle });
        AddPreviewField("Serial number", new TextBox { Width = 550, BorderStyle = BorderStyle.FixedSingle });
        AddPreviewField("Hardware specifications", new TextBox { Width = 550, Height = 50, Multiline = true, BorderStyle = BorderStyle.FixedSingle, ScrollBars = ScrollBars.Vertical });
        cardPanel.Controls.Add(fieldsPanel);
        saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; saveButton.Text = "Save record"; saveButton.DialogResult = DialogResult.OK; saveButton.Location = new Point(500, 735); saveButton.Size = new Size(112, 38);
        cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel; cancelButton.Location = new Point(624, 735); cancelButton.Size = new Size(112, 38);
        Controls.AddRange(new Control[] { headerPanel, cardPanel, saveButton, cancelButton }); AcceptButton = saveButton; CancelButton = cancelButton;
        Resize += (_, _) => { if (fieldsPanel != null && fieldsPanel.Controls.Count > 0) ResizeForFields(); };
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); cardPanel.ResumeLayout(false); ResumeLayout(false); PerformLayout();
    }

    private void AddPreviewField(string caption, Control input)
    {
        int height = input.Height > 30 ? 92 : 64;
        Panel row = new() { Width = 570, Height = height, Margin = new Padding(2, 2, 2, 4), BackColor = Color.Transparent };
        row.Controls.Add(new Label { Text = caption, Location = new Point(4, 2), Size = new Size(540, 20), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = NeumorphicTheme.Ink });
        input.Location = new Point(4, 25);
        row.Controls.Add(input);
        fieldsPanel.Controls.Add(row);
    }

    private static ComboBox PreviewChoice(string value)
    {
        ComboBox choice = new() { Width = 550, DropDownStyle = ComboBoxStyle.DropDownList };
        choice.Items.Add(value);
        choice.SelectedIndex = 0;
        return choice;
    }
}
