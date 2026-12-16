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
<<<<<<< HEAD
=======
        roleComboBox.SelectedIndex = 0;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        AcceptButton = signInButton;
        CancelButton = exitButton;
    }

    private void signInButton_Click(object? sender, EventArgs e)
    {
<<<<<<< HEAD
        SignedInUser = null;
        string user = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(this, "Enter both your username and password.", "Sign-in details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (string.IsNullOrWhiteSpace(user)) usernameTextBox.Focus(); else passwordTextBox.Focus();
            return;
        }

        // The account record supplies the user's name and role; sign-in has no role selector.
        SignedInUser = CheckFixStore.Authenticate(user, password);
        if (SignedInUser is null)
        {
            MessageBox.Show(this, "The username or password is invalid.", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
=======
        string user = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        string role = Convert.ToString(roleComboBox.SelectedItem) ?? "";

        SignedInUser = CheckFixStore.Authenticate(user, password, role);
        if (SignedInUser is null)
        {
            MessageBox.Show(this, "Use the demo account for the selected role. Password: checkfix123", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
