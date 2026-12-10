#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class PartEntryForm : Form
    {
        public string AssetTag => partSkuTextBox.Text.Trim();
        public string AssetName => partNameTextBox.Text.Trim();
        public string Description => descriptionTextBox.Text.Trim();
        public string AssetCategory => categoryComboBox.Text.Trim();
        public string AssetLocation => locationTextBox.Text.Trim();
        public string AssetBrand => brandTextBox.Text.Trim();
        public string AssetModel => modelTextBox.Text.Trim();
        public string SerialNumber => serialTextBox.Text.Trim();
        public DateTime PurchaseDate => purchaseDatePicker.Value.Date;
        public decimal Cost => costControl.Value;
        public string WarrantyExpiry => warrantyTextBox.Text.Trim();
        public string ItemCondition => conditionComboBox.Text;
        public string ItemStatus => statusComboBox.Text;
        public int Quantity => Decimal.ToInt32(quantityControl.Value);
        public string PhotoPath => photoPathTextBox.Text.Trim();

        public PartEntryForm()
        {
            InitializeComponent();
            NeumorphicTheme.Apply(this);
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            statusComboBox.Enabled = false;
            categoryComboBox.Items.Clear();
            categoryComboBox.Items.AddRange(CheckFixStore.Categories.Cast<object>().ToArray());
        }

        public PartEntryForm(DataGridViewRow row, string existingPhotoPath = "") : this()
        {
            Text = "Edit PC part | CheckFix";
            titleLabel.Text = "Edit PC component";
            partSkuTextBox.Text = Convert.ToString(row.Cells[0].Value);
            partSkuTextBox.ReadOnly = true;
            partNameTextBox.Text = Convert.ToString(row.Cells[1].Value);
            descriptionTextBox.Text = Convert.ToString(row.Cells[2].Value);
            categoryComboBox.Text = Convert.ToString(row.Cells[3].Value);
            brandTextBox.Text = Convert.ToString(row.Cells[4].Value);
            modelTextBox.Text = Convert.ToString(row.Cells[5].Value);
            serialTextBox.Text = Convert.ToString(row.Cells[6].Value);
            if (DateTime.TryParse(Convert.ToString(row.Cells[7].Value), out DateTime purchase)) purchaseDatePicker.Value = purchase;
            if (Decimal.TryParse(Convert.ToString(row.Cells[8].Value), System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out decimal cost)) costControl.Value = Math.Clamp(cost, costControl.Minimum, costControl.Maximum);
            warrantyTextBox.Text = Convert.ToString(row.Cells[9].Value);
            locationTextBox.Text = Convert.ToString(row.Cells[10].Value);
            conditionComboBox.Text = Convert.ToString(row.Cells[11].Value);
            statusComboBox.Text = Convert.ToString(row.Cells[12].Value);
            statusComboBox.Enabled = false;
            if (Int32.TryParse(Convert.ToString(row.Cells[13].Value), out int qty)) quantityControl.Value = Math.Clamp(qty, (int)quantityControl.Minimum, (int)quantityControl.Maximum);
            quantityControl.Enabled = false;
            photoPathTextBox.Text = existingPhotoPath;
        }

        public EquipmentItem ToEquipmentItem() => new(AssetTag, AssetName, Description, AssetCategory, AssetBrand, AssetModel, SerialNumber, PurchaseDate, Cost, WarrantyExpiry, AssetLocation, ItemCondition, ItemStatus, Quantity, PhotoPath);

        private void browsePhotoButton_Click(object sender, System.EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*", Title = "Choose an optional part photo" };
            if (dialog.ShowDialog(this) == DialogResult.OK) photoPathTextBox.Text = dialog.FileName;
        }

        private void saveButton_Click(object sender, System.EventArgs e)
        {
            if (AssetTag.Length == 0 || AssetName.Length == 0 || Description.Length == 0 || AssetCategory.Length == 0 ||
                AssetBrand.Length == 0 || AssetModel.Length == 0 || SerialNumber.Length == 0 || WarrantyExpiry.Length == 0 ||
                AssetLocation.Length == 0 || Quantity < 1 || PurchaseDate > DateTime.Today ||
                (!string.IsNullOrWhiteSpace(PhotoPath) && !System.IO.File.Exists(PhotoPath)))
            {
                MessageBox.Show(this, "Complete the part details. If you choose a photo, it must be an existing image. Purchase date cannot be in the future.", "Check part details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
