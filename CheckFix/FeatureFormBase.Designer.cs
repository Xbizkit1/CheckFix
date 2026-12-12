#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CheckFix
{
    partial class FeatureFormBase
    {
        private void InitializeComponent()
        {
            this.components = new Container();
            this.TitleLabel = new Label();
            this.DescriptionLabel = new Label();
            this.NoticeLabel = new Label();
            this.FilterTextBox = new TextBox();
            this.RecordsGrid = new DataGridView();
            this.PrimaryButton = new NeumorphicButton();
            this.SecondaryButton = new NeumorphicButton();
            this.TertiaryButton = new NeumorphicButton();
            this.CloseButton = new NeumorphicButton();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 237, 245);
            this.ClientSize = new Size(1120, 720);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.Text = "CheckFix PC parts workspace";
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            this.TitleLabel.ForeColor = Color.FromArgb(26, 43, 66);
            this.TitleLabel.Location = new Point(24, 22);
            this.TitleLabel.Text = "PC parts module";
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.ForeColor = Color.FromArgb(105, 119, 137);
            this.DescriptionLabel.Location = new Point(27, 63);
            this.DescriptionLabel.Text = "Manage components, service, and inventory.";
            this.NoticeLabel.AutoSize = true;
            this.NoticeLabel.ForeColor = Color.FromArgb(91, 128, 178);
            this.NoticeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.NoticeLabel.Location = new Point(27, 92);
            this.NoticeLabel.Text = "PROJECT 95% • UI DESIGN 100% • DEMO DATA";
            this.FilterTextBox.Location = new Point(25, 126);
            this.FilterTextBox.Size = new Size(290, 27);
            this.FilterTextBox.PlaceholderText = "Filter records...";
            this.FilterTextBox.TextChanged += new System.EventHandler(this.FilterTextBox_TextChanged);
            this.PrimaryButton.BackColor = Color.FromArgb(235, 240, 247);
            this.PrimaryButton.FlatStyle = FlatStyle.Flat;
            this.PrimaryButton.FlatAppearance.BorderSize = 0;
            this.PrimaryButton.ForeColor = NeumorphicTheme.Ink;
            this.PrimaryButton.Location = new Point(25, 166);
            this.PrimaryButton.Size = new Size(180, 38);
            this.PrimaryButton.Text = "Primary action";
            this.SecondaryButton.Location = new Point(215, 166);
            this.SecondaryButton.Size = new Size(180, 38);
            this.SecondaryButton.Text = "Secondary action";
            this.TertiaryButton.Location = new Point(405, 166);
            this.TertiaryButton.Size = new Size(180, 38);
            this.TertiaryButton.Text = "Other action";
            this.RecordsGrid.AllowUserToAddRows = false;
            this.RecordsGrid.AllowUserToDeleteRows = false;
            this.RecordsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.RecordsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.RecordsGrid.BackgroundColor = NeumorphicTheme.Surface;
            this.RecordsGrid.ColumnHeadersHeight = 38;
            this.RecordsGrid.Location = new Point(25, 220);
            this.RecordsGrid.ReadOnly = true;
            this.RecordsGrid.RowHeadersVisible = false;
            this.RecordsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.RecordsGrid.Size = new Size(1070, 430);
            this.RecordsGrid.EnableHeadersVisualStyles = false;
            this.RecordsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 247);
            this.RecordsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(54, 69, 88);
            this.CloseButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.CloseButton.DialogResult = DialogResult.Cancel;
            this.CloseButton.Location = new Point(975, 669);
            this.CloseButton.Size = new Size(120, 34);
            this.CloseButton.Text = "Close";
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.DescriptionLabel);
            this.Controls.Add(this.NoticeLabel);
            this.Controls.Add(this.FilterTextBox);
            this.Controls.Add(this.PrimaryButton);
            this.Controls.Add(this.SecondaryButton);
            this.Controls.Add(this.TertiaryButton);
            this.Controls.Add(this.RecordsGrid);
            this.Controls.Add(this.CloseButton);
            this.CancelButton = this.CloseButton;
            ApplyDerivedFormPreview();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}


