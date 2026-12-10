#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CheckFix.Services;

namespace CheckFix
{
    public partial class FeatureFormBase : Form
    {
        private IContainer components = null;
        protected Label TitleLabel = null;
        protected Label DescriptionLabel = null;
        protected Label NoticeLabel = null;
        protected TextBox FilterTextBox = null;
        protected DataGridView RecordsGrid = null;
        protected Button PrimaryButton = null;
        protected Button SecondaryButton = null;
        protected Button TertiaryButton = null;
        protected Button CloseButton = null;

        public FeatureFormBase() { InitializeComponent(); NeumorphicTheme.Apply(this); }

        protected void ConfigureFeature(string title, string description, string primary, string secondary, string tertiary)
        {
            Text = title + " | CheckFix";
            TitleLabel.Text = title;
            DescriptionLabel.Text = description;
            PrimaryButton.Text = primary;
            SecondaryButton.Text = secondary;
            TertiaryButton.Text = tertiary;
        }

        protected void SetNotice(string message) { NoticeLabel.Text = message; }

        protected override async void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            try { await CheckFixManager.SaveCurrentIfPersistentAsync(); }
            catch (Exception ex) { MessageBox.Show("Changes could not be saved to MySQL.\n\n" + ex.Message, "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        protected void AddTextColumns(params string[] names)
        {
            RecordsGrid.Columns.Clear();
            foreach (string name in names)
                RecordsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = name.Replace(" ", ""), HeaderText = name.ToUpperInvariant(), SortMode = DataGridViewColumnSortMode.Automatic });
        }

        protected int AddRecord(params string[] values) { return RecordsGrid.Rows.Add(values); }

        protected DataGridViewRow SelectedRecord()
        {
            if (RecordsGrid.CurrentRow == null || RecordsGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show(this, "Select a record first.", "Select a record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return RecordsGrid.CurrentRow;
        }

        private void FilterTextBox_TextChanged(object sender, System.EventArgs e)
        {
            string query = FilterTextBox.Text.Trim();
            foreach (DataGridViewRow row in RecordsGrid.Rows)
                row.Visible = query.Length == 0 || row.Cells.Cast<DataGridViewCell>().Any(cell => Convert.ToString(cell.Value).IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }
}


