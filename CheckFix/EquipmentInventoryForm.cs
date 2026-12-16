#nullable disable
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using CheckFix.Services;
namespace CheckFix
{
    public partial class EquipmentInventoryForm : FeatureFormBase
    {
        private readonly Dictionary<string, Image> imageCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly UserAccount currentUser;
        public EquipmentInventoryForm() : this(null) { }
        public EquipmentInventoryForm(UserAccount user)
        {
            currentUser = user;
            InitializeComponent();
            CheckFixStore.EnsureSeeded();
            ConfigureFeature("PC parts catalog and inventory", "Manage full PC component records, categories, storage locations, condition, status, photos, and stock history.", "Add PC part", "Retire selected", "Adjust stock / write-off");
            AddTextColumns("Part SKU", "Component", "Description", "Category", "Brand", "Model", "Serial no.", "Purchase date", "Cost", "Warranty expiry", "Shelf location", "Condition", "Status", "Qty", "Photo path", "Adjustment reason", "Key specifications", "Retail price");
            ConfigureImageColumn();
            foreach (EquipmentItem item in CheckFixStore.Parts) AddPartRow(item);
            PrimaryButton.Click += AddPart;
            SecondaryButton.Click += RetirePart;
            TertiaryButton.Click += AdjustQuantity;
            RecordsGrid.CellDoubleClick += EditPart;
            RecordsGrid.CellMouseDown += (s,e) => { if (e.Button == MouseButtons.Right && e.RowIndex >= 0) RecordsGrid.CurrentCell = RecordsGrid.Rows[e.RowIndex].Cells[0]; };
            ContextMenuStrip stockMenu = new ContextMenuStrip();
            stockMenu.Items.Add("Mark selected part lost", null, MarkLost);
            stockMenu.Items.Add("Restore selected lost part", null, RestoreLost);
            stockMenu.Items.Add("View inventory history", null, ViewHistory);
            RecordsGrid.ContextMenuStrip = stockMenu;
            if (user != null && user.Role != "Admin / Shop Manager")
            {
                PrimaryButton.Visible = false; SecondaryButton.Visible = false; TertiaryButton.Visible = false;
                RecordsGrid.CellDoubleClick -= EditPart;
            }
        }

        private void AddPart(object sender, System.EventArgs e)
        {
            using PartEntryForm dialog = new PartEntryForm();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (CheckFixManager.CurrentOrInMemory.GetEquipmentBySku(dialog.AssetTag) != null)
            {
                MessageBox.Show(this, "That part SKU is already in use.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EquipmentItem part = dialog.ToEquipmentItem();
            part.LastAdjustmentReason = string.IsNullOrWhiteSpace(dialog.AcquisitionNote) ? "Acquisition record not provided" : "Acquisition: " + dialog.AcquisitionNote;
            CheckFixManager.CurrentOrInMemory.AddEquipment(part);
            CheckFixStore.RecordInventoryEvent(part.AssetTag, "Acquisition", part.Quantity, "", part.Location, part.LastAdjustmentReason, currentUser?.DisplayName);
            AddPartRow(part);
            SetNotice("PC part added to shared inventory.");
        }

        private void EditPart(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = RecordsGrid.Rows[e.RowIndex];
            EquipmentItem currentPart = CheckFixManager.CurrentOrInMemory.GetEquipmentBySku(Convert.ToString(row.Cells[0].Value));
            if (currentPart == null) return;
            using PartEntryForm dialog = new PartEntryForm(row, currentPart.PhotoPath);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            EquipmentItem part = CheckFixManager.CurrentOrInMemory.GetEquipmentBySku(Convert.ToString(row.Cells[0].Value));
            if (part == null) return;
            EquipmentItem edited = dialog.ToEquipmentItem();
            int committed = CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out").Sum(c => c.Quantity)
                + CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity)
                + ShopStore.RepairReservedQuantity(part.AssetTag);
            if (edited.Quantity < committed)
            {
                MessageBox.Show(this, "Quantity cannot be lower than units already checked out or reserved. Use a reasoned stock adjustment after those commitments are cleared.", "Committed stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string previousLocation = part.Location;
            part.Name = edited.Name; part.Description = edited.Description; part.Category = edited.Category; part.Brand = edited.Brand;
            part.Model = edited.Model; part.SerialNumber = edited.SerialNumber; part.PurchaseDate = edited.PurchaseDate; part.Cost = edited.Cost;
            part.WarrantyExpiry = edited.WarrantyExpiry; part.Location = edited.Location; part.Condition = edited.Condition;
            part.RetailPrice = edited.RetailPrice; part.ReorderThreshold = edited.ReorderThreshold;
            part.Quantity = edited.Quantity; part.PhotoPath = edited.PhotoPath; part.KeySpecs = edited.KeySpecs;
            CheckFixStore.AddCategory(part.Category); CheckFixStore.AddLocation(part.Location);
            if (!previousLocation.Equals(part.Location, StringComparison.OrdinalIgnoreCase))
                CheckFixStore.RecordInventoryEvent(part.AssetTag, "Transfer", 0, previousLocation, part.Location, "Storage location updated", currentUser?.DisplayName);
            WritePartRow(row, part);
            SetNotice("Full component record updated in shared inventory. Category and location values were added to the catalogs.");
        }

        private void RetirePart(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord();
            if (row == null) return;
            EquipmentItem part = CheckFixStore.FindPart(Convert.ToString(row.Cells[0].Value));
            if (part == null) return;
            if (part.Status is "Checked Out" or "Under Maintenance" or "Allocated to Repair" || ShopStore.RepairReservedQuantity(part.AssetTag) > 0)
            {
                MessageBox.Show(this, "Return or resolve this part before retiring it.", "Part unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckFixStore.Reservations.Any(r => r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved")))
            {
                MessageBox.Show(this, "Decline or cancel active reservations before retiring this part.", "Active reservations", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            part.Status = "Retired"; row.Cells[12].Value = part.Status;
            CheckFixStore.RecordInventoryEvent(part.AssetTag, "Retirement", 0, part.Location, part.Location, "Equipment retired", currentUser?.DisplayName);
            SetNotice("Part retired and retained in the shared inventory history.");
        }

        private void AdjustQuantity(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord();
            if (row == null) return;
            if (!EntryDialogForm.TryShow(this, "Adjust part stock", out var values,
                new EntryField("delta", "Stock quantity change — Enter a positive number to add units or a negative number to write units off.", "number", Minimum: -100000, Maximum: 100000, Initial: "1"),
                new EntryField("reason", "Adjustment reason — Explain the stock count change for the inventory audit history.", "multiline"))) return;
            if (!int.TryParse(values["delta"], out int delta) || delta == 0 || string.IsNullOrWhiteSpace(values["reason"]))
            { MessageBox.Show(this, "Enter a non-zero whole number and a reason.", "Invalid adjustment", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            EquipmentItem part = CheckFixStore.FindPart(Convert.ToString(row.Cells[0].Value));
            int committed = part == null ? 0 :
                CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out").Sum(c => c.Quantity) +
                CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
            committed += part == null ? 0 : ShopStore.RepairReservedQuantity(part.AssetTag);
            if (part == null || part.Quantity + delta < committed)
            { MessageBox.Show(this, "Stock quantity cannot fall below zero or below units already checked out/reserved.", "Invalid quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            part.Quantity += delta; part.LastAdjustmentReason = values["reason"].Trim();
            CheckFixStore.RecordInventoryEvent(part.AssetTag, delta < 0 ? "Write-off / adjustment" : "Stock adjustment", delta, part.Location, part.Location, values["reason"].Trim(), currentUser?.DisplayName);
            row.Cells[13].Value = part.Quantity; row.Cells[15].Value = part.LastAdjustmentReason;
            SetNotice("Quantity updated by " + delta + " and reason saved. Use a negative change for a write-off.");
        }

        private void MarkLost(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord(); if (row == null) return;
            EquipmentItem part = CheckFixStore.FindPart(Convert.ToString(row.Cells[0].Value)); if (part == null) return;
            if (part.Status is "Retired" or "Under Maintenance" or "Lost") { MessageBox.Show(this, "This part cannot be marked Lost from its current state.", "Invalid status", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using IssueNoteForm prompt = new IssueNoteForm("Enter when/how the part was reported lost:", "Lost part report");
            if (prompt.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(prompt.Note)) return;
            foreach (LoanRecord checkout in CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out").ToList())
            {
                checkout.Status = "Lost";
                Borrower borrower = CheckFixStore.FindBorrower(checkout.BorrowerId);
                borrower?.RecordReturn(checkout.Quantity, false, true);
            }
            foreach (ReservationRecord request in CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved")))
                request.Status = "Declined";
            part.Status = "Lost"; part.LastAdjustmentReason = prompt.Note.Trim(); WritePartRow(row, part);
            CheckFixStore.RecordInventoryEvent(part.AssetTag, "Lost", 0, part.Location, part.Location, prompt.Note.Trim(), currentUser?.DisplayName);
            SetNotice("Part marked Lost; active checkout records and borrower damage holds were updated.");
        }

        private void RestoreLost(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord(); if (row == null) return;
            EquipmentItem part = CheckFixStore.FindPart(Convert.ToString(row.Cells[0].Value)); if (part == null || part.Status != "Lost") return;
            using IssueNoteForm prompt = new IssueNoteForm("Enter the reason and inspection note for restoring this part:", "Restore lost part");
            if (prompt.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(prompt.Note)) return;
            part.Status = "Available"; part.Condition = "Needs Inspection"; part.LastAdjustmentReason = "Restored: " + prompt.Note.Trim();
            CheckFixStore.RecordInventoryEvent(part.AssetTag, "Recovered", 0, part.Location, part.Location, prompt.Note.Trim(), currentUser?.DisplayName);
            WritePartRow(row, part); SetNotice("Part restored to inventory with a required inspection condition.");
        }
        private void ViewHistory(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord(); if (row == null) return;
            string tag = Convert.ToString(row.Cells[0].Value);
            string history = string.Join(Environment.NewLine, CheckFixStore.InventoryEvents.Where(item => item.AssetTag == tag).OrderByDescending(item => item.RecordedAt)
                .Select(item => $"{item.RecordedAt:g}  {item.EventType}  Qty {item.QuantityDelta:+#;-#;0}  {item.FromLocation} → {item.ToLocation}  by {item.RecordedBy}: {item.Reason}"));
            MessageBox.Show(this, string.IsNullOrWhiteSpace(history) ? "No inventory history has been recorded for this part yet." : history,
                tag + " history", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void AddPartRow(EquipmentItem part)
        {
            int index = RecordsGrid.Rows.Add(part.AssetTag, part.Name, part.Description, part.Category, part.Brand, part.Model, part.SerialNumber,
                part.PurchaseDate.ToShortDateString(), part.Cost.ToString("C2"), part.WarrantyExpiry, part.Location,
                part.Condition, part.Status, part.Quantity.ToString(), LoadProductImage(part.PhotoPath), part.LastAdjustmentReason, part.KeySpecs, part.RetailPrice.ToString("C2"));
            RecordsGrid.Rows[index].Height = 62;
        }

        private void WritePartRow(DataGridViewRow row, EquipmentItem part)
        {
            row.Cells[1].Value = part.Name; row.Cells[2].Value = part.Description; row.Cells[3].Value = part.Category;
            row.Cells[4].Value = part.Brand; row.Cells[5].Value = part.Model; row.Cells[6].Value = part.SerialNumber;
            row.Cells[7].Value = part.PurchaseDate.ToShortDateString(); row.Cells[8].Value = part.Cost.ToString("C2");
            row.Cells[9].Value = part.WarrantyExpiry; row.Cells[10].Value = part.Location; row.Cells[11].Value = part.Condition;
            row.Cells[12].Value = part.Status; row.Cells[13].Value = part.Quantity; row.Cells[14].Value = LoadProductImage(part.PhotoPath);
            row.Cells[15].Value = part.LastAdjustmentReason;
            row.Cells[16].Value = part.KeySpecs;
            row.Cells[17].Value = part.RetailPrice.ToString("C2");
        }

        private void ConfigureImageColumn()
        {
            if (RecordsGrid.Columns.Count <= 14) return;
            RecordsGrid.Columns.RemoveAt(14);
            RecordsGrid.Columns.Insert(14, new DataGridViewImageColumn
            {
                Name = "ProductImage", HeaderText = "PRODUCT IMAGE", ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 92, MinimumWidth = 76, AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = { NullValue = null }
            });
            RecordsGrid.RowTemplate.Height = 62;
        }

        private Image LoadProductImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            string fullPath = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(fullPath)) return null;
            if (imageCache.TryGetValue(fullPath, out Image cached)) return cached;
            try
            {
                using FileStream stream = File.OpenRead(fullPath);
                using Image source = Image.FromStream(stream);
                Image thumbnail = new Bitmap(source);
                imageCache[fullPath] = thumbnail;
                return thumbnail;
            }
            catch (ArgumentException) { return null; }
            catch (IOException) { return null; }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Image image in imageCache.Values) image.Dispose();
                imageCache.Clear();
            }
            base.Dispose(disposing);
        }
    }
}

