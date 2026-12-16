using System.Drawing;
using System.Windows.Forms;

namespace CheckFix;

public sealed class DepartmentPickerForm : Form
{
    private readonly ComboBox departmentCombo = new();

    public string Department => departmentCombo.Text.Trim();

    public DepartmentPickerForm()
    {
        Text = "Select department | CheckFix";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 190);
        BackColor = NeumorphicTheme.Canvas;
        Font = new Font("Segoe UI", 9F);

        Controls.Add(new Label
        {
            Text = "Choose a department or type a new one.",
            Location = new Point(24, 24),
            AutoSize = true,
            ForeColor = NeumorphicTheme.Ink
        });
        departmentCombo.DropDownStyle = ComboBoxStyle.DropDown;
        departmentCombo.Location = new Point(24, 62);
        departmentCombo.Size = new Size(412, 30);
        if (!DesignTime.IsActive)
        {
            CheckFixStore.EnsureSeeded();
            departmentCombo.Items.AddRange(CheckFixStore.GetDepartmentOptions().Cast<object>().ToArray());
        }
        Controls.Add(departmentCombo);

        Button continueButton = new() { Text = "Continue", Location = new Point(258, 122), Size = new Size(86, 34) };
        Button cancelButton = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(350, 122), Size = new Size(86, 34) };
        continueButton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(Department))
            {
                MessageBox.Show(this, "Select a department or type a department name.", "Department required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(continueButton);
        Controls.Add(cancelButton);
        AcceptButton = continueButton;
        CancelButton = cancelButton;
    }
}
