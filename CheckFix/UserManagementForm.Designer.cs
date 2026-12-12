#nullable disable
namespace CheckFix
{
    partial class UserManagementForm
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "UserManagementForm";
            ConfigureFeaturePreview("User and borrower setup", "Manage staff access and register customer profiles.", "Create user account", "Activate / suspend", "Edit policies", "User ID", "Username", "Name", "Role", "Department", "Status");
            this.ResumeLayout(false);
        }
    }
}

