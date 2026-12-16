using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;

namespace CheckFix;

public partial class EntryDialogForm : Form
{
    private readonly Dictionary<string, Control> inputs = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, Control> Inputs => inputs;
    public event Action? ValuesChanged;

    public EntryDialogForm()
    {
        InitializeComponent();
        NeumorphicTheme.Apply(this);
<<<<<<< HEAD
        saveButton.Click += (_, _) =>
        {
            if (!ValidateEntry())
            {
                DialogResult = DialogResult.None;
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };
=======
        saveButton.Click += (_, _) => { if (!ValidateEntry()) DialogResult = DialogResult.None; };
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }

    protected virtual bool ValidateEntry() => true;

<<<<<<< HEAD
    private void EntryDialogForm_Resize(object? sender, EventArgs e)
    {
        if (fieldsPanel != null && fieldsPanel.Controls.Count > 0)
            ResizeForFields();
    }

    public static bool TryShow(IWin32Window owner, string title, out Dictionary<string, string> values, params EntryField[] fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
=======
    public static bool TryShow(IWin32Window owner, string title, out Dictionary<string, string> values, params EntryField[] fields)
    {
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        using EntryDialogForm dialog = new();
        dialog.Configure(title, fields);
        if (dialog.ShowDialog(owner) != DialogResult.OK) { values = new(StringComparer.OrdinalIgnoreCase); return false; }
        values = fields.ToDictionary(field => field.Key, field => dialog.Value(field.Key), StringComparer.OrdinalIgnoreCase);
        return true;
    }

    public void Configure(string title, params EntryField[] fields)
    {
<<<<<<< HEAD
        ArgumentNullException.ThrowIfNull(fields);
        string? duplicateKey = fields.Where(field => !string.IsNullOrWhiteSpace(field.Key))
            .GroupBy(field => field.Key, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1)?.Key;
        if (duplicateKey != null)
            throw new ArgumentException($"The entry form contains the field key '{duplicateKey}' more than once.", nameof(fields));

        titleLabel.Text = title;
        Text = "CheckFix entry form";
        descriptionLabel.Text = HelpText(title);
        foreach (Control oldRow in fieldsPanel.Controls) oldRow.Dispose();
=======
        titleLabel.Text = title;
        Text = "CheckFix entry form";
        descriptionLabel.Text = HelpText(title);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        fieldsPanel.Controls.Clear();
        inputs.Clear();
        foreach (EntryField field in fields)
        {
<<<<<<< HEAD
            if (string.IsNullOrWhiteSpace(field.Key))
                throw new ArgumentException("Entry field keys cannot be empty.", nameof(fields));
            if ((field.Kind is "number" or "decimal") && field.Minimum > field.Maximum)
                throw new ArgumentException($"The minimum value exceeds the maximum for {field.Label}.", nameof(fields));
=======
            if (field.Kind is "choice" or "editable-choice" && (field.Options == null || field.Options.Length == 0))
                throw new InvalidOperationException($"No options are available for {field.Label}.");
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

            bool detailed = field.Label.Contains(" — ", StringComparison.Ordinal);
            string[] labelParts = detailed ? field.Label.Split(" — ", 2) : new[] { field.Label };
            Panel row = new() { Width = 570, Height = (field.Kind == "multiline" ? 108 : 82) + (detailed ? 20 : 0), Margin = new Padding(2, 2, 2, 6), BackColor = Color.Transparent };
            row.Controls.Add(new Label { Text = labelParts[0], Location = new Point(4, 0), Size = new Size(550, 20), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = NeumorphicTheme.Ink });
            if (detailed) row.Controls.Add(new Label { Text = labelParts[1], Location = new Point(4, 18), Size = new Size(550, 18), Font = new Font("Segoe UI", 8F), ForeColor = NeumorphicTheme.Muted });
            int inputY = detailed ? 42 : 28;
            Control input;
            Control? accessory = null;
            if (field.Kind is "choice" or "editable-choice")
            {
                ComboBox combo = new() { DropDownStyle = field.Kind == "choice" ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown, Location = new Point(4, inputY), Size = new Size(550, 28) };
<<<<<<< HEAD
                string[] options = field.Options ?? Array.Empty<string>();
                if (options.Length == 0 && field.Kind == "choice")
                {
                    combo.Items.Add("No options available");
                    combo.SelectedIndex = 0;
                    combo.Enabled = false;
                }
                else
                {
                    combo.Items.AddRange(options.Cast<object>().ToArray());
                    int index = field.Initial == null ? -1 : Array.IndexOf(options, field.Initial);
                    if (options.Length > 0) combo.SelectedIndex = index >= 0 ? index : 0;
                    else if (field.Initial != null) combo.Text = field.Initial;
                }
                input = combo;
                combo.SelectedIndexChanged += (_, _) => ValuesChanged?.Invoke();
            }
            else if (field.Kind == "check")
            {
                CheckBox check = new() { Text = "Yes — confirmed after completing the required inspection", Location = new Point(4, inputY), Size = new Size(550, 26), Enabled = !field.ReadOnly };
                check.Checked = bool.TryParse(field.Initial, out bool initiallyChecked) && initiallyChecked;
                check.CheckedChanged += (_, _) => ValuesChanged?.Invoke();
                input = check;
            }
=======
                combo.Items.AddRange(field.Options!.Cast<object>().ToArray());
                int index = field.Initial == null ? -1 : Array.IndexOf(field.Options!, field.Initial);
                combo.SelectedIndex = index >= 0 ? index : 0;
                input = combo;
                combo.SelectedIndexChanged += (_, _) => ValuesChanged?.Invoke();
            }
            else if (field.Kind == "check") input = new CheckBox { Text = "Yes — confirmed after completing the required inspection", Location = new Point(4, inputY), Size = new Size(550, 26), Enabled = !field.ReadOnly };
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            else if (field.Kind == "date")
            {
                DateTimePicker date = new() { Format = DateTimePickerFormat.Short, Location = new Point(4, inputY), Size = new Size(550, 28), Enabled = !field.ReadOnly };
                if (DateTime.TryParse(field.Initial, out DateTime initialDate)) date.Value = initialDate < date.MinDate ? date.MinDate : initialDate > date.MaxDate ? date.MaxDate : initialDate;
                input = date;
<<<<<<< HEAD
                date.ValueChanged += (_, _) => ValuesChanged?.Invoke();
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            }
            else if (field.Kind == "file")
            {
                TextBox path = new() { Location = new Point(4, inputY), Size = new Size(448, 28), Text = field.Initial ?? "", ReadOnly = field.ReadOnly };
                Button browse = new() { Location = new Point(458, inputY), Size = new Size(96, 28), Text = "Browse…", Enabled = !field.ReadOnly };
                browse.Click += (_, _) =>
                {
                    using OpenFileDialog picker = new() { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*", Title = "Choose an optional image" };
                    if (picker.ShowDialog(this) == DialogResult.OK) path.Text = picker.FileName;
                };
<<<<<<< HEAD
                accessory = browse; input = path;
=======
                accessory = browse; input = path; row.Height = 64;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            }
            else if (field.Kind is "number" or "decimal")
            {
                NumericUpDown numeric = new() { Location = new Point(4, inputY), Size = new Size(550, 28), Minimum = field.Minimum, Maximum = field.Maximum, DecimalPlaces = field.Kind == "decimal" ? 2 : 0, ThousandsSeparator = true, ReadOnly = field.ReadOnly };
                if (decimal.TryParse(field.Initial, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal initial)) numeric.Value = Math.Clamp(initial, numeric.Minimum, numeric.Maximum);
                input = numeric;
                numeric.ValueChanged += (_, _) => ValuesChanged?.Invoke();
            }
            else input = new TextBox { Location = new Point(4, inputY), Size = new Size(550, field.Kind == "multiline" ? 54 : 28), Multiline = field.Kind == "multiline", ScrollBars = field.Kind == "multiline" ? ScrollBars.Vertical : ScrollBars.None, Text = field.Initial ?? "", ReadOnly = field.ReadOnly, UseSystemPasswordChar = field.Kind == "password" };
            if (input is TextBox textInput) textInput.TextChanged += (_, _) => ValuesChanged?.Invoke();

            if (field.ReadOnly && input is ComboBox comboInput) comboInput.Enabled = false;

            row.Controls.Add(input);
            if (accessory != null) row.Controls.Add(accessory);
<<<<<<< HEAD
            row.Height = Math.Max(row.Height, inputY + input.Height + 6);
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            fieldsPanel.Controls.Add(row);
            inputs[field.Key] = input;
        }
        NeumorphicTheme.Apply(fieldsPanel);
        ResizeForFields();
    }

    private void ResizeForFields()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        int rowsHeight = fieldsPanel.Controls.Cast<Control>().Sum(control => control.Height + control.Margin.Vertical);
        int requestedHeight = headerPanel.Height + 26 + rowsHeight + 44 + 62;
        int screenHeight = Screen.FromControl(this).WorkingArea.Height;
        int targetWidth = fieldsPanel.Controls.Count <= 2 ? 650 : 790;
        Width = Math.Min(targetWidth, Screen.FromControl(this).WorkingArea.Width - 40);
        Height = Math.Min(Math.Max(390, requestedHeight), Math.Max(420, screenHeight - 40));
        int cardTop = headerPanel.Height + 16;
        int footer = 58;
        cardPanel.Location = new Point(22, cardTop);
        cardPanel.Size = new Size(ClientSize.Width - 44, ClientSize.Height - cardTop - footer);
        foreach (Control row in fieldsPanel.Controls)
        {
            row.Width = Math.Max(570, fieldsPanel.ClientSize.Width - 28);
<<<<<<< HEAD
            Control? browseButton = row.Controls.Cast<Control>().FirstOrDefault(child => child is Button);
            foreach (Control child in row.Controls)
            {
                if (child is Label) child.Width = row.Width - 16;
                if (child is TextBox && browseButton != null)
                    child.Width = row.Width - browseButton.Width - 28;
                else if (child is TextBox or ComboBox or NumericUpDown or DateTimePicker)
                    child.Width = row.Width - 16;
            }
            if (browseButton != null) browseButton.Location = new Point(row.Width - browseButton.Width - 12, browseButton.Location.Y);
=======
            foreach (Control child in row.Controls)
            {
                if (child is Label) child.Width = row.Width - 16;
                if (child is TextBox or ComboBox or NumericUpDown or DateTimePicker) child.Width = row.Width - 16;
            }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        }
        saveButton.Location = new Point(ClientSize.Width - 260, ClientSize.Height - 52);
        cancelButton.Location = new Point(ClientSize.Width - 136, ClientSize.Height - 52);
    }

    private static string HelpText(string title) => title switch
    {
            "Register customer device" => "Link a customer-owned PC or laptop to their service history. Enter the serial number when available.",
            "Start POS sale" => "Select the customer account for this sale. The account is printed on the receipt and used for purchase history.",
            "Add PC component" or "Edit PC component" => "Enter the component identity, specifications, stock, warranty, and store pricing. Required details are checked before saving.",
            "Create reservation request" => "Select the part, borrower, quantity, and date range. Availability and borrower limits are checked before saving.",
            "Issue PC part" => "Confirm who receives the part, its condition when issued, and the approved due date.",
            "Record late-fee payment" => "Select the checkout balance, enter the amount received, and record the payment method and note.",
            "Create staff account" => "Create a named staff login, choose the least-privileged role needed, and assign a department.",
            "Report component maintenance" => "Identify the affected part, describe the fault or inspection, and assign a technician or vendor.",
            "Schedule maintenance" => "Choose the date the selected work order is expected to begin.",
            "Complete maintenance work" => "Describe the work completed and enter the total service cost for the work order.",
            "Adjust part stock" => "Enter a positive quantity to add or a negative quantity for a write-off, then record the reason.",
            "Register customer" => "Create a customer account so sales, trade-ins, devices, and repair jobs can be linked to one profile.",
            "Repair intake ticket" => "Record the customer-owned device, reported fault, intake condition, accessories received, fee estimate, and assigned technician.",
            "Diagnostics and repair quote" => "Document the diagnosis, labor estimate, requested replacement part, and estimated customer charge.",
            "Record customer quote decision" => "Record the customer’s decision and the channel used so repair work has an approval record.",
            "Repair invoice payment" => "Collect the approved repair total and choose the method used for payment before releasing the device.",
            "Post-repair quality check" => "Record the test performed and choose whether the repair needs more testing or is ready for pickup.",
            "Receive supplier restock" => "Record which supplier delivered the part, the units received, and the updated unit purchase cost.",
            "Add supplier" => "Create a supplier contact record used for restock and purchasing history.",
            "Pricing and shop policies" => "Set the default retail markup, sales tax, repair labor rate, reorder alert, and service warranty duration.",
            "Choose checkout slip" => "Select a saved checkout record to preview or print its receipt.",
        _ => "Enter the requested information. Use the descriptions beneath field names for units, purpose, and required details."
    };

    public string Value(string key)
    {
        if (!inputs.TryGetValue(key, out Control? control)) return "";
        return control switch
        {
            TextBox text => text.Text.Trim(),
<<<<<<< HEAD
            ComboBox combo => !combo.Enabled && combo.Items.Count == 1 && Equals(combo.Items[0], "No options available")
                ? ""
                : combo.SelectedItem == null ? combo.Text.Trim() : Convert.ToString(combo.SelectedItem) ?? "",
            NumericUpDown numeric => numeric.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            DateTimePicker date => date.Value.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            CheckBox check => check.Checked.ToString(System.Globalization.CultureInfo.InvariantCulture),
=======
            ComboBox combo => combo.SelectedItem == null ? combo.Text.Trim() : Convert.ToString(combo.SelectedItem) ?? "",
            NumericUpDown numeric => numeric.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            DateTimePicker date => date.Value.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            _ => ""
        };
    }

    public void SetValue(string key, string value)
    {
        if (!inputs.TryGetValue(key, out Control? control)) return;
        switch (control)
        {
            case TextBox text: text.Text = value; break;
            case ComboBox combo:
                int index = -1;
                for (int i = 0; i < combo.Items.Count; i++) if (string.Equals(Convert.ToString(combo.Items[i]), value, StringComparison.OrdinalIgnoreCase)) { index = i; break; }
                if (index >= 0) combo.SelectedIndex = index; else combo.Text = value;
                break;
            case NumericUpDown numeric when decimal.TryParse(value, System.Globalization.NumberStyles.Number | System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out decimal number): numeric.Value = Math.Clamp(number, numeric.Minimum, numeric.Maximum); break;
            case DateTimePicker date when DateTime.TryParse(value, out DateTime dateValue): date.Value = dateValue < date.MinDate ? date.MinDate : dateValue > date.MaxDate ? date.MaxDate : dateValue; break;
            case CheckBox check: check.Checked = bool.TryParse(value, out bool checkedValue) && checkedValue; break;
        }
    }

    public void SetOptions(string key, IEnumerable<string> options, string? selected = null)
    {
        if (!inputs.TryGetValue(key, out Control? control) || control is not ComboBox combo) return;
        string previous = selected ?? combo.Text;
<<<<<<< HEAD
        string[] optionList = options.ToArray();
        combo.BeginUpdate(); combo.Items.Clear(); combo.Enabled = true;
        if (optionList.Length == 0 && combo.DropDownStyle == ComboBoxStyle.DropDownList)
        {
            combo.Items.Add("No options available");
            combo.SelectedIndex = 0;
            combo.Enabled = false;
            combo.EndUpdate();
            return;
        }
        combo.Items.AddRange(optionList.Cast<object>().ToArray());
=======
        combo.BeginUpdate(); combo.Items.Clear(); combo.Items.AddRange(options.Cast<object>().ToArray());
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        int index = -1;
        for (int i = 0; i < combo.Items.Count; i++) if (string.Equals(Convert.ToString(combo.Items[i]), previous, StringComparison.OrdinalIgnoreCase)) { index = i; break; }
        if (combo.Items.Count > 0) combo.SelectedIndex = index >= 0 ? index : 0;
        combo.EndUpdate();
    }
}

public sealed record EntryField(string Key, string Label, string Kind, string[]? Options = null,
    decimal Minimum = 0, decimal Maximum = 100000000m, string? Initial = null, bool ReadOnly = false);
