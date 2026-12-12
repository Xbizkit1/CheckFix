using System.ComponentModel;

namespace CheckFix;

public partial class LoginForm : Form
{
    public UserAccount? SignedInUser { get; private set; }
    public LoginForm()
    {
        InitializeComponent();
        NeumorphicTheme.Apply(this);
        CheckFixStore.EnsureSeeded();
        roleComboBox.SelectedIndex = 0;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        AcceptButton = signInButton;
        CancelButton = exitButton;
    }

    private void signInButton_Click(object? sender, EventArgs e)
    {
        string user = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        string role = Convert.ToString(roleComboBox.SelectedItem) ?? "";

        SignedInUser = CheckFixStore.Authenticate(user, password, role);
        if (SignedInUser is null)
        {
            MessageBox.Show(this, "Use the demo account for the selected role. Password: checkfix123", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            passwordTextBox.SelectAll();
            passwordTextBox.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void exitButton_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
