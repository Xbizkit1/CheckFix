using System.ComponentModel;
using System.Drawing;
using System.IO;
using CheckFix.Services;

namespace CheckFix;

public partial class Form1 : Form
{
    private readonly BindingList<EquipmentItem> assets = CheckFixStore.Parts;
    private readonly BindingList<LoanRecord> loans = CheckFixStore.Checkouts;
    private readonly BindingList<WorkOrder> workOrders = CheckFixStore.WorkOrders;
    private readonly UserAccount? signedInUser;
    private readonly Dictionary<string, Image> productImageCache = new(StringComparer.OrdinalIgnoreCase);
    private EquipmentItem? selectedEquipment;

    public Form1() : this(null) { }

    public Form1(UserAccount? user)
    {
        InitializeComponent();
        NeumorphicTheme.Apply(this);
        sidebar!.BackColor = Color.FromArgb(28, 43, 63);
        brandLabel!.ForeColor = Color.White;
        brandSubLabel!.ForeColor = Color.FromArgb(170, 190, 216);
        workspaceLabel!.ForeColor = Color.FromArgb(170, 190, 216);
        dashboardTab!.Resize += (_, _) => { LayoutDashboardMetrics(); SizeProductCardHosts(); };
        equipmentTab!.Resize += (_, _) => SizeProductCardHosts();
        LayoutDashboardMetrics();
        SizeProductCardHosts();
<<<<<<< HEAD
        Button lowStockDetailsButton = new NeumorphicButton
        {
            Text = "View details",
            Location = new Point(15, 92),
            Size = new Size(128, 24),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        lowStockDetailsButton.Click += (_, _) => ShowLowStockAlerts();
        overdueCard.Controls.Add(lowStockDetailsButton);
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            EquipmentItem preview = new("CPU-1001", "AMD Ryzen 7 7800X3D", "8-core AM5 desktop processor", "CPU", "AMD", "7800X3D", "Preview", DateTime.Today, 449m, "2028-12-31", "CPU shelf A1", "Sealed", "Available", 3);
            dashboardCards!.Controls.Add(CreateProductCard(preview));
            equipmentCards!.Controls.Add(CreateProductCard(preview));
            return;
        }
        CheckFixStore.EnsureSeeded();
        signedInUser = user;
        SetActiveNavigation(navDashboard);
        if (user != null)
        {
            Text = "CheckFix PC parts workspace — " + user.DisplayName + " (" + user.Role + ")";
            bool isManager = user.Role == "Admin / Shop Manager";
            navUsers!.Visible = isManager;
            navMaintenance!.Visible = true;
            navReturns!.Visible = true;
            navReports!.Visible = isManager;
            navPayments!.Visible = true;
            addEquipmentButton!.Visible = isManager;
            manageInventoryButton!.Visible = isManager;
            checkoutButton!.Visible = false;
            returnButton!.Visible = false;
            sendMaintenanceButton!.Visible = false;
            completeMaintenanceButton!.Visible = false;
            workspaceTabs!.TabPages.Remove(checkoutTab!);
            workspaceTabs.TabPages.Remove(maintenanceTab!);
        }
        BindViews();
        RefreshDashboard();
    }

    private void navDashboard_Click(object? sender, EventArgs e) { workspaceTabs.SelectedTab = dashboardTab; SetActiveNavigation(navDashboard); }
    private void navEquipment_Click(object? sender, EventArgs e) { workspaceTabs.SelectedTab = equipmentTab; SetActiveNavigation(navEquipment); }
    private void navCheckouts_Click(object? sender, EventArgs e) { OpenRetail(0); }
    private void navMaintenance_Click(object? sender, EventArgs e) { OpenRetail(2); }
    private void navUsers_Click(object sender, EventArgs e) { using (UserManagementForm form = new UserManagementForm(signedInUser)) form.ShowDialog(this); RefreshDashboard(); }
    private void navReturns_Click(object sender, EventArgs e) { OpenRetail(3); }
    private void navReports_Click(object sender, EventArgs e) { OpenRetail(5); }
    private void OpenRetail(int tabIndex) { if (signedInUser == null) return; using RetailOperationsForm form = new(signedInUser, tabIndex); form.ShowDialog(this); RefreshDashboard(); }
    private void navPayments_Click(object? sender, EventArgs e)
    {
        if (signedInUser == null) return;
        using RetailOperationsForm form = new(signedInUser, 1);
        form.ShowDialog(this);
        RefreshDashboard();
    }
    private void workspaceTabs_SelectedIndexChanged(object? sender, EventArgs e)
    {
        pageTitle.Text = workspaceTabs.SelectedTab?.Text ?? "PC parts overview";
        SetActiveNavigation(workspaceTabs.SelectedTab == equipmentTab ? navEquipment : navDashboard);
    }

    private void SetActiveNavigation(Button? active)
    {
        Button[] navigation = { navDashboard, navEquipment, navCheckouts, navMaintenance, navUsers, navReturns, navReports, navPayments };
        foreach (Button button in navigation)
        {
            if (!button.Visible) continue;
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(218, 232, 251) : sidebar.BackColor;
            button.ForeColor = selected ? Color.FromArgb(42, 91, 151) : Color.FromArgb(232, 239, 248);
            button.Tag = selected ? "nav-active" : "nav-idle";
            button.Invalidate();
        }
    }
    private void BindViews()
    {
        equipmentGrid.DataSource = assets;
        dashboardGrid.DataSource = assets;
        checkoutGrid.DataSource = VisibleCheckouts();
        maintenanceGrid.DataSource = workOrders;
    }

    private void RefreshDashboard()
    {
        availableValue.Text = assets.Sum(a => a.Quantity).ToString();
        checkedOutValue.Text = ShopStore.Sales.Where(s => s.SoldAt.Date == DateTime.Today).Sum(s => s.Total).ToString("C0");
        maintenanceValue.Text = ShopStore.Repairs.Count(t => t.Status is not ("Completed" or "Cancelled")).ToString();
<<<<<<< HEAD
        overdueValue.Text = LowStockParts().Count().ToString();
=======
        overdueValue.Text = assets.Count(a => a.Quantity <= a.ReorderThreshold).ToString();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        List<LoanRecord> visibleLoans = new();
        statusLabel.Text = $"CheckFix retail and repair shop  ·  {assets.Count} products  ·  {ShopStore.Customers.Count} customers  ·  {ShopStore.Repairs.Count} repair tickets";
        dashboardGrid.DataSource = null; dashboardGrid.DataSource = assets;
        equipmentGrid.DataSource = null; equipmentGrid.DataSource = FilteredAssets();
        checkoutGrid.DataSource = null; checkoutGrid.DataSource = visibleLoans;
        maintenanceGrid.DataSource = null; maintenanceGrid.DataSource = workOrders;
        FormatGrid(dashboardGrid); FormatGrid(equipmentGrid); FormatGrid(checkoutGrid); FormatGrid(maintenanceGrid);
        BuildProductCards(dashboardCards, assets);
        BuildProductCards(equipmentCards, FilteredAssets());
    }

<<<<<<< HEAD
    private IEnumerable<EquipmentItem> LowStockParts() => assets
        .Where(part => part.Quantity <= part.ReorderThreshold)
        .OrderBy(part => part.Quantity)
        .ThenBy(part => part.Name, StringComparer.OrdinalIgnoreCase);

    private void ShowLowStockAlerts()
    {
        EquipmentItem[] lowStock = LowStockParts().ToArray();
        using Form dialog = new()
        {
            Text = "Low stock alerts",
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(760, 480),
            MinimumSize = new Size(620, 360),
            BackColor = Color.FromArgb(243, 246, 250)
        };
        Label description = new()
        {
            Text = lowStock.Length == 0
                ? "No parts are at or below their reorder point."
                : $"{lowStock.Length} part(s) are at or below their reorder point. Restock before demand exceeds available stock.",
            Location = new Point(20, 18),
            AutoSize = true,
            ForeColor = Color.FromArgb(72, 89, 111)
        };
        DataGridView grid = new()
        {
            Location = new Point(18, 52),
            Size = new Size(708, 320),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };
        grid.Columns.Add("Sku", "SKU");
        grid.Columns.Add("Part", "PART");
        grid.Columns.Add("Quantity", "ON HAND");
        grid.Columns.Add("Reorder", "REORDER AT");
        foreach (EquipmentItem part in lowStock)
            grid.Rows.Add(part.AssetTag, part.Name, part.Quantity, part.ReorderThreshold);
        dialog.Controls.Add(description);
        dialog.Controls.Add(grid);

        bool canRestock = signedInUser?.Role == "Admin / Shop Manager";
        Button closeButton = new NeumorphicButton
        {
            Text = canRestock ? "Close" : "Done",
            DialogResult = DialogResult.Cancel,
            Size = new Size(110, 36),
            Location = new Point(616, 386),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };
        dialog.Controls.Add(closeButton);
        dialog.CancelButton = closeButton;
        if (canRestock)
        {
            Button restockButton = new NeumorphicButton
            {
                Text = "Receive restock",
                Size = new Size(150, 36),
                Location = new Point(450, 386),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            restockButton.Click += (_, _) => dialog.DialogResult = DialogResult.OK;
            dialog.Controls.Add(restockButton);
            dialog.AcceptButton = restockButton;
        }
        NeumorphicTheme.Apply(dialog);
        if (dialog.ShowDialog(this) == DialogResult.OK && canRestock && signedInUser != null)
        {
            using RetailOperationsForm stock = new(signedInUser, 4);
            stock.ShowDialog(this);
            RefreshDashboard();
        }
    }

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private IEnumerable<LoanRecord> VisibleCheckouts()
    {
        return loans.ToList();
    }

    private IEnumerable<EquipmentItem> FilteredAssets()
    {
        string query = searchBox.Text.Trim();
        string category = categoryFilter.SelectedItem?.ToString() ?? "All part categories";
        return assets.Where(a => (category.StartsWith("All", StringComparison.OrdinalIgnoreCase) || a.Category == category) &&
            (query.Length == 0 || $"{a.AssetTag} {a.Name} {a.Description} {a.Brand} {a.Model} {a.KeySpecs} {a.SerialNumber} {a.Category} {a.Location} {a.Status}".Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    private static void FormatGrid(DataGridView grid)
    {
        if (grid.Columns.Contains("AssetTag")) grid.Columns[nameof(EquipmentItem.AssetTag)]!.HeaderText = "ASSET TAG";
        if (grid.Columns.Contains("Name")) grid.Columns[nameof(EquipmentItem.Name)]!.HeaderText = "EQUIPMENT";
        if (grid.Columns.Contains("Category")) grid.Columns[nameof(EquipmentItem.Category)]!.HeaderText = "CATEGORY";
        if (grid.Columns.Contains("Location")) grid.Columns[nameof(EquipmentItem.Location)]!.HeaderText = "LOCATION";
        if (grid.Columns.Contains("Status")) grid.Columns[nameof(EquipmentItem.Status)]!.HeaderText = "STATUS";
        if (grid.Columns.Contains("Borrower")) grid.Columns[nameof(LoanRecord.Borrower)]!.HeaderText = "BORROWER";
        if (grid.Columns.Contains("DueDate")) grid.Columns[nameof(LoanRecord.DueDate)]!.DefaultCellStyle.Format = "MMM d, yyyy";
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e)
    {
        equipmentGrid.DataSource = FilteredAssets().ToList();
        FormatGrid(equipmentGrid);
        BuildProductCards(equipmentCards, FilteredAssets());
    }

    private void AddEquipmentButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new PartEntryForm();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (CheckFixManager.CurrentOrInMemory.GetEquipmentBySku(dialog.AssetTag) != null)
        {
            MessageBox.Show(this, "That part SKU is already in use.", "Duplicate asset tag", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        EquipmentItem added = dialog.ToEquipmentItem();
        added.LastAdjustmentReason = string.IsNullOrWhiteSpace(dialog.AcquisitionNote) ? "Acquisition record not provided" : "Acquisition: " + dialog.AcquisitionNote;
        CheckFixManager.CurrentOrInMemory.AddEquipment(added);
        CheckFixStore.RecordInventoryEvent(added.AssetTag, "Acquisition", added.Quantity, "", added.Location, added.LastAdjustmentReason, signedInUser?.DisplayName ?? "Staff");
        RefreshDashboard();
    }

    private void ManageInventoryButton_Click(object? sender, EventArgs e)
    {
        using EquipmentInventoryForm form = new EquipmentInventoryForm(signedInUser);
        form.ShowDialog(this);
        RefreshDashboard();
    }

    private void CheckoutButton_Click(object? sender, EventArgs e)
    {
        var item = SelectedEquipment(checkoutGrid);
        if (item is null) { MessageBox.Show(this, "Select an available component in the parts catalog first.", "Select equipment", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (item.Status != "Available") { MessageBox.Show(this, "Only components marked Available can be issued.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        int committed = CheckFixStore.Checkouts.Where(c => c.AssetTag == item.AssetTag && c.Status == "Checked Out").Sum(c => c.Quantity)
            + CheckFixStore.Reservations.Where(r => r.AssetTag == item.AssetTag && (r.Status == "Requested" || r.Status == "Approved") && r.PickupDate <= DateTime.Today && r.ReturnDate >= DateTime.Today).Sum(r => r.Quantity);
        if (item.Quantity - committed < 1) { MessageBox.Show(this, "No unreserved unit is available today.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        using var dialog = new PartIssueForm();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        Borrower? borrower = CheckFixStore.FindBorrower(dialog.BorrowerId);
        if (borrower == null || !borrower.CanBorrow) { MessageBox.Show(this, "That borrower is missing, suspended, at their limit, or has unresolved damage.", "Borrower not eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (CheckFixStore.Reservations.Any(r => r.AssetTag == item.AssetTag && r.BorrowerId != borrower.BorrowerId && r.Status == "Approved" && r.PickupDate <= DateTime.Today && r.ReturnDate >= DateTime.Today))
        { MessageBox.Show(this, "This part is reserved for another borrower today.", "Reservation conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (dialog.DueDate.Date <= DateTime.Today || dialog.DueDate.Date > DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays)) { MessageBox.Show(this, "Choose a due date within the current checkout policy.", "Invalid due date", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        item.Status = "Checked Out";
        borrower.RecordCheckout();
        loans.Add(new(CheckFixStore.NextId("C-", loans.Select(l => l.CheckoutId)), item.AssetTag, borrower.BorrowerId, DateTime.Today, dialog.DueDate, signedInUser?.DisplayName ?? "Staff", dialog.CheckoutCondition));
        CheckFixStore.RecalculatePartStatus(item.AssetTag);
        RefreshDashboard();
        LoanRecord issued = loans.Last();
        ReceiptPrinter.ShowCheckoutReceipt(this, issued);
    }

    private void ReturnButton_Click(object? sender, EventArgs e)
    {
        if (checkoutGrid.CurrentRow?.DataBoundItem is not LoanRecord loan || loan.Status != "Checked Out")
        { MessageBox.Show(this, "Select an active checkout to record a return.", "Select checkout", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        using ReturnConditionForm form = new ReturnConditionForm(loan.CheckoutId, signedInUser?.DisplayName ?? "Staff");
        form.ShowDialog(this);
        RefreshDashboard();
    }
    private void SendMaintenanceButton_Click(object? sender, EventArgs e)
    {
        EquipmentItem? item = selectedEquipment;
        if (item is null) { MessageBox.Show(this, "Select an asset in the equipment catalog first.", "Select equipment", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (item.Status is "Checked Out" or "Under Maintenance" or "Retired" or "Lost") { MessageBox.Show(this, "Return the part first. It must not already be retired, lost, or under repair.", "Part unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string note = PromptText("Describe the part fault:", "Report component repair");
        if (string.IsNullOrWhiteSpace(note)) return;
        item.Status = "Under Maintenance";
        workOrders.Add(new(CheckFixStore.NextId("M-", workOrders.Select(w => w.WorkOrderId)), item.AssetTag, note.Trim(), signedInUser?.DisplayName ?? "Staff", "Reported"));
        RefreshDashboard();
        workspaceTabs.SelectedTab = maintenanceTab;
    }

    private void CompleteMaintenanceButton_Click(object? sender, EventArgs e)
    {
        if (maintenanceGrid.CurrentRow?.DataBoundItem is not WorkOrder work || work.Status is "Completed" or "Cancelled")
        { MessageBox.Show(this, "Select an open work order.", "Select work order", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        using MaintenanceManagementForm form = new MaintenanceManagementForm(work.WorkOrderId);
        form.ShowDialog(this);
        RefreshDashboard();
    }
    private EquipmentItem? SelectedEquipment(DataGridView grid)
    {
        if (selectedEquipment != null) return selectedEquipment;
        if (grid.CurrentRow?.DataBoundItem is EquipmentItem direct) return direct;
        return selectedEquipment;
    }

    private void LayoutDashboardMetrics()
    {
        if (dashboardTab == null) return;
        const int left = 20, gap = 14, top = 22, height = 122;
        int availableWidth = Math.Max(0, dashboardTab.ClientSize.Width - left * 2);
        int width = Math.Max(150, (availableWidth - gap * 3) / 4);
        Panel[] cards = { availableCard, checkedOutCard, maintenanceCard, overdueCard };
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Location = new Point(left + i * (width + gap), top);
            cards[i].Size = new Size(width, height);
            foreach (Control child in cards[i].Controls)
                if (child is Label && child != labelAvailable && child != labelCheckedOut && child != labelMaintenance && child != labelOverdue)
                    child.Width = Math.Max(90, width - 30);
        }
    }

    private void SizeProductCardHosts()
    {
        SizeHost(dashboardCards);
        SizeHost(equipmentCards);

        static void SizeHost(FlowLayoutPanel host)
        {
            if (host?.Parent == null) return;
            host.Width = Math.Max(360, host.Parent.ClientSize.Width - host.Left - 20);
            host.AutoScroll = false;
            host.AutoSize = false;
            host.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            host.WrapContents = true;
            host.FlowDirection = FlowDirection.LeftToRight;
            if (host.Parent is ScrollableControl scrollable) scrollable.AutoScroll = true;
            int columns = Math.Max(1, (host.ClientSize.Width - host.Padding.Horizontal) / 312);
            int rows = Math.Max(1, (int)Math.Ceiling(host.Controls.Count / (double)columns));
            host.Height = rows * 306 + host.Padding.Vertical;
        }
    }

    private void BuildProductCards(FlowLayoutPanel host, IEnumerable<EquipmentItem> parts)
    {
        List<EquipmentItem> items = parts.ToList();
        host.WrapContents = true;
        host.FlowDirection = FlowDirection.LeftToRight;
        host.SuspendLayout();
        host.Controls.Clear();
        if (items.Count == 0)
        {
            host.Controls.Add(new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = NeumorphicTheme.Muted,
                Margin = new Padding(14),
                Size = new Size(Math.Max(260, host.ClientSize.Width - 44), 66),
                Text = "No parts match this view. Try a different search or category.",
                TextAlign = ContentAlignment.MiddleCenter
            });
        }
        else
        {
            foreach (EquipmentItem part in items) host.Controls.Add(CreateProductCard(part));
        }
        host.ResumeLayout(true);
        SizeProductCardHosts();
        UpdateCardSelection();
    }

    private Control CreateProductCard(EquipmentItem part)
    {
        NeumorphicPanel card = new()
        {
            BackColor = part.AssetTag == selectedEquipment?.AssetTag ? Color.FromArgb(218, 230, 246) : NeumorphicTheme.Surface,
            Margin = new Padding(10),
            Size = new Size(292, 286),
            Tag = part.AssetTag
        };
        PictureBox photo = new()
        {
            BackColor = Color.White,
            Image = LoadProductImage(part.PhotoPath),
            Location = new Point(14, 14),
            Size = new Size(104, 100),
            SizeMode = PictureBoxSizeMode.Zoom,
            TabStop = false
        };
        Label name = CardLabel(part.Name, new Point(128, 14), new Size(146, 44), 10.5F, true, NeumorphicTheme.Ink);
        Label sku = CardLabel(part.AssetTag + "  •  " + part.Category, new Point(128, 61), new Size(148, 24), 8F, true, Color.FromArgb(91, 128, 178));
        Label status = CardLabel(part.Status.ToUpperInvariant(), new Point(128, 86), new Size(148, 24), 8F, true, StatusColor(part.Status));
        Label description = CardLabel(part.Description, new Point(14, 124), new Size(262, 55), 8.5F, false, NeumorphicTheme.Muted);
        int reservedOrIssued = CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out").Sum(c => c.Quantity)
            + CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved") && r.PickupDate <= DateTime.Today && r.ReturnDate >= DateTime.Today).Sum(r => r.Quantity);
        int availableUnits = part.Status is "Available" or "In Stock" ? Math.Max(0, part.Quantity - reservedOrIssued) : 0;
        Label details = CardLabel("Retail   " + part.RetailPrice.ToString("C2") + "\r\nStock   " + availableUnits + " units  ·  " + part.Condition,
            new Point(14, 185), new Size(262, 45), 8.5F, true, NeumorphicTheme.Ink);
        Label hint = CardLabel(part.AssetTag == selectedEquipment?.AssetTag ? "Selected product" : "Click to select this component",
            new Point(14, 239), new Size(262, 24), 8F, false, NeumorphicTheme.Muted);
        hint.Tag = "selection-hint";
        card.Controls.AddRange(new Control[] { photo, name, sku, status, description, details, hint });
        AttachCardSelection(card, part);
        return card;
    }

    private static Label CardLabel(string text, Point location, Size size, float fontSize, bool bold, Color color)
    {
        return new Label
        {
            AutoEllipsis = true,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = color,
            Location = location,
            Size = size,
            Text = text,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private static Color StatusColor(string status) => status switch
    {
        "Available" => Color.FromArgb(27, 139, 111),
        "Checked Out" => Color.FromArgb(91, 128, 178),
        "Under Maintenance" => Color.FromArgb(213, 137, 42),
        "Lost" or "Retired" => Color.FromArgb(195, 74, 74),
        _ => NeumorphicTheme.Muted
    };

    private void AttachCardSelection(Control control, EquipmentItem part)
    {
        control.Click += (s, e) => { selectedEquipment = CheckFixStore.FindPart(part.AssetTag) ?? part; UpdateCardSelection(); };
        foreach (Control child in control.Controls) AttachCardSelection(child, part);
    }

    private void UpdateCardSelection()
    {
        foreach (FlowLayoutPanel host in new[] { dashboardCards, equipmentCards })
            foreach (Control control in host.Controls)
                if (control is NeumorphicPanel card)
                {
                    card.BackColor = string.Equals(Convert.ToString(card.Tag), selectedEquipment?.AssetTag, StringComparison.OrdinalIgnoreCase)
                        ? Color.FromArgb(218, 230, 246) : NeumorphicTheme.Surface;
                    bool selected = string.Equals(Convert.ToString(card.Tag), selectedEquipment?.AssetTag, StringComparison.OrdinalIgnoreCase);
                    Control? hint = card.Controls.Cast<Control>().FirstOrDefault(child => Equals(child.Tag, "selection-hint"));
                    if (hint != null) hint.Text = selected ? "Selected for checkout or repair" : "Click to select this component";
                }
    }

    private Image? LoadProductImage(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        string fullPath = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath)) return null;
        if (productImageCache.TryGetValue(fullPath, out Image? cached)) return cached;
        try
        {
            using FileStream stream = File.OpenRead(fullPath);
            using Image source = Image.FromStream(stream);
            Image copy = new Bitmap(source);
            productImageCache[fullPath] = copy;
            return copy;
        }
        catch (ArgumentException) { return null; }
        catch (IOException) { return null; }
    }

    private string PromptText(string prompt, string title)
    {
        using var dialog = new IssueNoteForm(prompt, title);
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.Note : string.Empty;
    }

}




