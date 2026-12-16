#nullable disable
namespace CheckFix
{
    partial class UserManagementForm
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "UserManagementForm";
            ConfigureFeaturePreview("Staff account management", "Create and manage staff access for the retail and repair shop.", "Create staff account", "Activate / suspend", "Staff roles", "User ID", "Username", "Name", "Role", "Department", "Status");
            this.ResumeLayout(false);
        }
    }
}

