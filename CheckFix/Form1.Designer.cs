#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CheckFix
{
    partial class Form1
    {
        private IContainer components = null;
        private Panel sidebar = null;
        private Label brandLabel = null;
        private Label brandSubLabel = null;
        private Label milestoneLabel = null;
        private Label workspaceLabel = null;
        private Label pageTitle = null;
        private Label pageSubtitle = null;
        private TabControl workspaceTabs = null;
        private TabPage dashboardTab = null;
        private TabPage equipmentTab = null;
        private TabPage checkoutTab = null;
        private TabPage maintenanceTab = null;
        private Label availableValue = null;
        private Label checkedOutValue = null;
        private Label maintenanceValue = null;
        private Label overdueValue = null;
        private Label dashSectionLabel = null;
        private Label dashHintLabel = null;
        private DataGridView dashboardGrid = null;
        private FlowLayoutPanel dashboardCards = null;
        private Label catalogTitleLabel = null;
        private Label catalogHintLabel = null;
        private TextBox searchBox = null;
        private ComboBox categoryFilter = null;
        private DataGridView equipmentGrid = null;
        private FlowLayoutPanel equipmentCards = null;
        private Label checkoutTitleLabel = null;
        private Label checkoutHintLabel = null;
        private DataGridView checkoutGrid = null;
        private Label maintenanceTitleLabel = null;
        private Label maintenanceHintLabel = null;
        private DataGridView maintenanceGrid = null;
        private Label statusLabel = null;
        private Label labelAvailable = null;
        private Label labelCheckedOut = null;
        private Label labelMaintenance = null;
        private Label labelOverdue = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Image image in productImageCache.Values) image.Dispose();
                productImageCache.Clear();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            sidebar = new Panel();
            brandLabel = new Label();
            brandSubLabel = new Label();
            milestoneLabel = new Label();
            workspaceLabel = new Label();
            navDashboard = new NeumorphicButton();
            navEquipment = new NeumorphicButton();
            navCheckouts = new NeumorphicButton();
            navMaintenance = new NeumorphicButton();
            navUsers = new NeumorphicButton();
            navReturns = new NeumorphicButton();
            navReports = new NeumorphicButton();
            navPayments = new NeumorphicButton();
            pageTitle = new Label();
            pageSubtitle = new Label();
            workspaceTabs = new TabControl();
            dashboardTab = new TabPage();
            availableCard = new NeumorphicPanel();
            labelAvailable = new Label();
            availableValue = new Label();
            checkedOutCard = new NeumorphicPanel();
            labelCheckedOut = new Label();
            checkedOutValue = new Label();
            maintenanceCard = new NeumorphicPanel();
            labelMaintenance = new Label();
            maintenanceValue = new Label();
            overdueCard = new NeumorphicPanel();
            labelOverdue = new Label();
            overdueValue = new Label();
            dashSectionLabel = new Label();
            dashHintLabel = new Label();
            dashboardGrid = new DataGridView();
            dashboardCards = new FlowLayoutPanel();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            equipmentTab = new TabPage();
            catalogTitleLabel = new Label();
            catalogHintLabel = new Label();
            searchBox = new TextBox();
            categoryFilter = new ComboBox();
            addEquipmentButton = new NeumorphicButton();
            manageInventoryButton = new NeumorphicButton();
            equipmentGrid = new DataGridView();
            equipmentCards = new FlowLayoutPanel();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            checkoutTab = new TabPage();
            checkoutTitleLabel = new Label();
            checkoutHintLabel = new Label();
            checkoutButton = new NeumorphicButton();
            returnButton = new NeumorphicButton();
            checkoutGrid = new DataGridView();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            maintenanceTab = new TabPage();
            maintenanceTitleLabel = new Label();
            maintenanceHintLabel = new Label();
            sendMaintenanceButton = new NeumorphicButton();
            completeMaintenanceButton = new NeumorphicButton();
            maintenanceGrid = new DataGridView();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
            statusLabel = new Label();
            sidebar.SuspendLayout();
            workspaceTabs.SuspendLayout();
            dashboardTab.SuspendLayout();
            availableCard.SuspendLayout();
            checkedOutCard.SuspendLayout();
            maintenanceCard.SuspendLayout();
            overdueCard.SuspendLayout();
            ((ISupportInitialize)dashboardGrid).BeginInit();
            equipmentTab.SuspendLayout();
            ((ISupportInitialize)equipmentGrid).BeginInit();
            checkoutTab.SuspendLayout();
            ((ISupportInitialize)checkoutGrid).BeginInit();
            maintenanceTab.SuspendLayout();
            ((ISupportInitialize)maintenanceGrid).BeginInit();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(232, 237, 245);
            sidebar.Controls.Add(brandLabel);
            sidebar.Controls.Add(brandSubLabel);
            sidebar.Controls.Add(milestoneLabel);
            sidebar.Controls.Add(workspaceLabel);
            sidebar.Controls.Add(navDashboard);
            sidebar.Controls.Add(navEquipment);
            sidebar.Controls.Add(navCheckouts);
            sidebar.Controls.Add(navMaintenance);
            sidebar.Controls.Add(navUsers);
            sidebar.Controls.Add(navReturns);
            sidebar.Controls.Add(navReports);
            sidebar.Controls.Add(navPayments);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(242, 850);
            sidebar.TabIndex = 4;
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            brandLabel.ForeColor = Color.FromArgb(29, 45, 67);
            brandLabel.Location = new Point(18, 22);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new Size(145, 37);
            brandLabel.TabIndex = 0;
            brandLabel.Text = "CHECKFIX";
            // 
            // brandSubLabel
            // 
            brandSubLabel.AutoSize = true;
            brandSubLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            brandSubLabel.ForeColor = Color.FromArgb(150, 169, 192);
            brandSubLabel.Location = new Point(19, 53);
            brandSubLabel.Name = "brandSubLabel";
            brandSubLabel.Size = new Size(221, 19);
            brandSubLabel.TabIndex = 1;
            brandSubLabel.Text = "PC PARTS • REPAIR WORKSHOP";
            // 
            // milestoneLabel
            // 
            milestoneLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            milestoneLabel.ForeColor = Color.FromArgb(91, 128, 178);
            milestoneLabel.Location = new Point(19, 106);
            milestoneLabel.Name = "milestoneLabel";
            milestoneLabel.Size = new Size(174, 43);
            milestoneLabel.TabIndex = 2;
            milestoneLabel.Text = "RETAIL SALES\r\nREPAIR SERVICE";
            // 
            // workspaceLabel
            // 
            workspaceLabel.AutoSize = true;
            workspaceLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            workspaceLabel.ForeColor = Color.FromArgb(133, 151, 174);
            workspaceLabel.Location = new Point(19, 181);
            workspaceLabel.Name = "workspaceLabel";
            workspaceLabel.Size = new Size(94, 19);
            workspaceLabel.TabIndex = 3;
            workspaceLabel.Text = "WORKSPACE";
            // 
            // navDashboard
            // 
            navDashboard.BackColor = Color.FromArgb(235, 240, 247);
            navDashboard.FlatAppearance.BorderSize = 0;
            navDashboard.FlatStyle = FlatStyle.Flat;
            navDashboard.ForeColor = Color.FromArgb(29, 45, 67);
            navDashboard.Location = new Point(8, 211);
            navDashboard.Name = "navDashboard";
            navDashboard.Size = new Size(188, 38);
            navDashboard.TabIndex = 4;
            navDashboard.Text = "Overview";
            navDashboard.TextAlign = ContentAlignment.MiddleLeft;
            navDashboard.UseVisualStyleBackColor = false;
            navDashboard.Click += navDashboard_Click;
            // 
            // navEquipment
            // 
            navEquipment.BackColor = Color.FromArgb(232, 237, 245);
            navEquipment.FlatAppearance.BorderSize = 0;
            navEquipment.FlatStyle = FlatStyle.Flat;
            navEquipment.ForeColor = Color.FromArgb(29, 45, 67);
            navEquipment.Location = new Point(8, 258);
            navEquipment.Name = "navEquipment";
            navEquipment.Size = new Size(188, 38);
            navEquipment.TabIndex = 5;
            navEquipment.Text = "PC parts catalog";
            navEquipment.TextAlign = ContentAlignment.MiddleLeft;
            navEquipment.UseVisualStyleBackColor = false;
            navEquipment.Click += navEquipment_Click;
            // 
            // navCheckouts
            // 
            navCheckouts.BackColor = Color.FromArgb(232, 237, 245);
            navCheckouts.FlatAppearance.BorderSize = 0;
            navCheckouts.FlatStyle = FlatStyle.Flat;
            navCheckouts.ForeColor = Color.FromArgb(29, 45, 67);
            navCheckouts.Location = new Point(8, 305);
            navCheckouts.Name = "navCheckouts";
            navCheckouts.Size = new Size(188, 38);
            navCheckouts.TabIndex = 6;
            navCheckouts.Text = "POS / sales";
            navCheckouts.TextAlign = ContentAlignment.MiddleLeft;
            navCheckouts.UseVisualStyleBackColor = false;
            navCheckouts.Click += navCheckouts_Click;
            // 
            // navMaintenance
            // 
            navMaintenance.BackColor = Color.FromArgb(232, 237, 245);
            navMaintenance.FlatAppearance.BorderSize = 0;
            navMaintenance.FlatStyle = FlatStyle.Flat;
            navMaintenance.ForeColor = Color.FromArgb(29, 45, 67);
            navMaintenance.Location = new Point(8, 352);
            navMaintenance.Name = "navMaintenance";
            navMaintenance.Size = new Size(188, 38);
            navMaintenance.TabIndex = 7;
            navMaintenance.Text = "Repair tickets";
            navMaintenance.TextAlign = ContentAlignment.MiddleLeft;
            navMaintenance.UseVisualStyleBackColor = false;
            navMaintenance.Click += navMaintenance_Click;
            // 
            // navUsers
            // 
            navUsers.BackColor = Color.FromArgb(232, 237, 245);
            navUsers.FlatAppearance.BorderSize = 0;
            navUsers.FlatStyle = FlatStyle.Flat;
            navUsers.ForeColor = Color.FromArgb(29, 45, 67);
            navUsers.Location = new Point(8, 399);
            navUsers.Name = "navUsers";
            navUsers.Size = new Size(188, 38);
            navUsers.TabIndex = 8;
            navUsers.Text = "Team accounts";
            navUsers.TextAlign = ContentAlignment.MiddleLeft;
            navUsers.UseVisualStyleBackColor = false;
            navUsers.Click += navUsers_Click;
            // 
            // navReturns
            // 
            navReturns.BackColor = Color.FromArgb(232, 237, 245);
            navReturns.FlatAppearance.BorderSize = 0;
            navReturns.FlatStyle = FlatStyle.Flat;
            navReturns.ForeColor = Color.FromArgb(29, 45, 67);
            navReturns.Location = new Point(8, 446);
            navReturns.Name = "navReturns";
            navReturns.Size = new Size(188, 38);
            navReturns.TabIndex = 9;
            navReturns.Text = "Customers / devices";
            navReturns.TextAlign = ContentAlignment.MiddleLeft;
            navReturns.UseVisualStyleBackColor = false;
            navReturns.Click += navReturns_Click;
            // 
            // navReports
            // 
            navReports.BackColor = Color.FromArgb(232, 237, 245);
            navReports.FlatAppearance.BorderSize = 0;
            navReports.FlatStyle = FlatStyle.Flat;
            navReports.ForeColor = Color.FromArgb(29, 45, 67);
            navReports.Location = new Point(8, 493);
            navReports.Name = "navReports";
            navReports.Size = new Size(188, 38);
            navReports.TabIndex = 10;
            navReports.Text = "Reports";
            navReports.TextAlign = ContentAlignment.MiddleLeft;
            navReports.UseVisualStyleBackColor = false;
            navReports.Click += navReports_Click;
            // 
            // navPayments
            // 
            navPayments.BackColor = Color.FromArgb(232, 237, 245);
            navPayments.FlatAppearance.BorderSize = 0;
            navPayments.FlatStyle = FlatStyle.Flat;
            navPayments.ForeColor = Color.FromArgb(29, 45, 67);
            navPayments.Location = new Point(8, 540);
            navPayments.Name = "navPayments";
            navPayments.Size = new Size(188, 38);
            navPayments.TabIndex = 11;
            navPayments.Text = "Buybacks / trade-ins";
            navPayments.TextAlign = ContentAlignment.MiddleLeft;
            navPayments.UseVisualStyleBackColor = false;
            navPayments.Click += navPayments_Click;
            // 
            // pageTitle
            // 
            pageTitle.AutoSize = true;
            pageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            pageTitle.ForeColor = Color.FromArgb(26, 43, 66);
            pageTitle.Location = new Point(255, 24);
            pageTitle.Name = "pageTitle";
            pageTitle.Size = new Size(437, 46);
            pageTitle.TabIndex = 2;
            pageTitle.Text = "Retail and repair overview";
            // 
            // pageSubtitle
            // 
            pageSubtitle.AutoSize = true;
            pageSubtitle.ForeColor = Color.FromArgb(105, 119, 137);
            pageSubtitle.Location = new Point(258, 62);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(392, 20);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Track components, stock, assigned parts, and repair status.";
            // 
            // workspaceTabs
            // 
            workspaceTabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            workspaceTabs.Controls.Add(dashboardTab);
            workspaceTabs.Controls.Add(equipmentTab);
            workspaceTabs.Location = new Point(248, 103);
            workspaceTabs.Name = "workspaceTabs";
            workspaceTabs.SelectedIndex = 0;
            workspaceTabs.Size = new Size(1038, 680);
            workspaceTabs.TabIndex = 0;
            workspaceTabs.SelectedIndexChanged += workspaceTabs_SelectedIndexChanged;
            // 
            // dashboardTab
            // 
            dashboardTab.Controls.Add(availableCard);
            dashboardTab.Controls.Add(checkedOutCard);
            dashboardTab.Controls.Add(maintenanceCard);
            dashboardTab.Controls.Add(overdueCard);
            dashboardTab.Controls.Add(dashSectionLabel);
            dashboardTab.Controls.Add(dashHintLabel);
            dashboardTab.Controls.Add(dashboardGrid);
            dashboardTab.Controls.Add(dashboardCards);
            dashboardTab.Location = new Point(4, 29);
            dashboardTab.Name = "dashboardTab";
            dashboardTab.Size = new Size(1030, 647);
            dashboardTab.TabIndex = 0;
            dashboardTab.Text = "Overview";
            dashboardTab.UseVisualStyleBackColor = true;
            // 
            // availableCard
            // 
            availableCard.BackColor = Color.FromArgb(255, 255, 255);
            availableCard.Controls.Add(labelAvailable);
            availableCard.Controls.Add(availableValue);
            availableCard.Location = new Point(20, 22);
            availableCard.Name = "availableCard";
            availableCard.Size = new Size(225, 122);
            availableCard.TabIndex = 0;
            // 
            // labelAvailable
            // 
            labelAvailable.AutoSize = true;
            labelAvailable.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelAvailable.ForeColor = Color.FromArgb(112, 125, 142);
            labelAvailable.Location = new Point(16, 15);
            labelAvailable.Name = "labelAvailable";
            labelAvailable.Size = new Size(125, 20);
            labelAvailable.TabIndex = 0;
            labelAvailable.Text = "UNITS IN STOCK";
            // 
            // availableValue
            // 
            availableValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            availableValue.ForeColor = Color.FromArgb(27, 139, 111);
            availableValue.Location = new Point(15, 42);
            availableValue.Name = "availableValue";
            availableValue.Size = new Size(190, 50);
            availableValue.TabIndex = 1;
            availableValue.Text = "0";
            // 
            // checkedOutCard
            // 
            checkedOutCard.BackColor = Color.FromArgb(255, 255, 255);
            checkedOutCard.Controls.Add(labelCheckedOut);
            checkedOutCard.Controls.Add(checkedOutValue);
            checkedOutCard.Location = new Point(265, 22);
            checkedOutCard.Name = "checkedOutCard";
            checkedOutCard.Size = new Size(225, 122);
            checkedOutCard.TabIndex = 1;
            // 
            // labelCheckedOut
            // 
            labelCheckedOut.AutoSize = true;
            labelCheckedOut.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelCheckedOut.ForeColor = Color.FromArgb(112, 125, 142);
            labelCheckedOut.Location = new Point(16, 15);
            labelCheckedOut.Name = "labelCheckedOut";
            labelCheckedOut.Size = new Size(105, 20);
            labelCheckedOut.TabIndex = 0;
            labelCheckedOut.Text = "SALES TODAY";
            // 
            // checkedOutValue
            // 
            checkedOutValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            checkedOutValue.ForeColor = Color.FromArgb(91, 128, 178);
            checkedOutValue.Location = new Point(15, 42);
            checkedOutValue.Name = "checkedOutValue";
            checkedOutValue.Size = new Size(190, 50);
            checkedOutValue.TabIndex = 1;
            checkedOutValue.Text = "0";
            // 
            // maintenanceCard
            // 
            maintenanceCard.BackColor = Color.FromArgb(255, 255, 255);
            maintenanceCard.Controls.Add(labelMaintenance);
            maintenanceCard.Controls.Add(maintenanceValue);
            maintenanceCard.Location = new Point(510, 22);
            maintenanceCard.Name = "maintenanceCard";
            maintenanceCard.Size = new Size(225, 122);
            maintenanceCard.TabIndex = 2;
            // 
            // labelMaintenance
            // 
            labelMaintenance.AutoSize = true;
            labelMaintenance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelMaintenance.ForeColor = Color.FromArgb(112, 125, 142);
            labelMaintenance.Location = new Point(16, 15);
            labelMaintenance.Name = "labelMaintenance";
            labelMaintenance.Size = new Size(125, 20);
            labelMaintenance.TabIndex = 0;
            labelMaintenance.Text = "ACTIVE REPAIRS";
            // 
            // maintenanceValue
            // 
            maintenanceValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            maintenanceValue.ForeColor = Color.FromArgb(213, 137, 42);
            maintenanceValue.Location = new Point(15, 42);
            maintenanceValue.Name = "maintenanceValue";
            maintenanceValue.Size = new Size(190, 50);
            maintenanceValue.TabIndex = 1;
            maintenanceValue.Text = "0";
            // 
            // overdueCard
            // 
            overdueCard.BackColor = Color.FromArgb(255, 255, 255);
            overdueCard.Controls.Add(labelOverdue);
            overdueCard.Controls.Add(overdueValue);
            overdueCard.Location = new Point(755, 22);
            overdueCard.Name = "overdueCard";
            overdueCard.Size = new Size(225, 122);
            overdueCard.TabIndex = 3;
            // 
            // labelOverdue
            // 
            labelOverdue.AutoSize = true;
            labelOverdue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelOverdue.ForeColor = Color.FromArgb(112, 125, 142);
            labelOverdue.Location = new Point(16, 15);
            labelOverdue.Name = "labelOverdue";
            labelOverdue.Size = new Size(151, 20);
            labelOverdue.TabIndex = 0;
            labelOverdue.Text = "LOW STOCK ALERTS";
            // 
            // overdueValue
            // 
            overdueValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            overdueValue.ForeColor = Color.FromArgb(195, 74, 74);
            overdueValue.Location = new Point(15, 42);
            overdueValue.Name = "overdueValue";
            overdueValue.Size = new Size(190, 50);
            overdueValue.TabIndex = 1;
            overdueValue.Text = "0";
            // 
            // dashSectionLabel
            // 
            dashSectionLabel.AutoSize = true;
            dashSectionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dashSectionLabel.ForeColor = Color.FromArgb(36, 52, 73);
            dashSectionLabel.Location = new Point(22, 166);
            dashSectionLabel.Name = "dashSectionLabel";
            dashSectionLabel.Size = new Size(157, 28);
            dashSectionLabel.TabIndex = 4;
            dashSectionLabel.Text = "Shop inventory";
            // 
            // dashHintLabel
            // 
            dashHintLabel.AutoSize = true;
            dashHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            dashHintLabel.Location = new Point(22, 192);
            dashHintLabel.Name = "dashHintLabel";
            dashHintLabel.Size = new Size(420, 20);
            dashHintLabel.TabIndex = 5;
            dashHintLabel.Text = "CPU, GPU, motherboard, memory, cooling, storage, and power";
            // 
            // dashboardGrid
            // 
            dashboardGrid.AllowUserToAddRows = false;
            dashboardGrid.AllowUserToDeleteRows = false;
            dashboardGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dashboardGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dashboardGrid.BackgroundColor = Color.FromArgb(255, 255, 255);
            dashboardGrid.ColumnHeadersHeight = 29;
            dashboardGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dashboardGrid.Location = new Point(20, 222);
            dashboardGrid.Name = "dashboardGrid";
            dashboardGrid.ReadOnly = true;
            dashboardGrid.RowHeadersVisible = false;
            dashboardGrid.RowHeadersWidth = 51;
            dashboardGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dashboardGrid.Size = new Size(970, 385);
            dashboardGrid.TabIndex = 6;
            dashboardGrid.Visible = false;
            // 
            // dashboardCards
            // 
            dashboardCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dashboardCards.AutoScroll = true;
            dashboardCards.BackColor = Color.FromArgb(243, 246, 250);
            dashboardCards.Location = new Point(20, 222);
            dashboardCards.Name = "dashboardCards";
            dashboardCards.Padding = new Padding(8);
            dashboardCards.Size = new Size(970, 385);
            dashboardCards.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // equipmentTab
            // 
            equipmentTab.Controls.Add(catalogTitleLabel);
            equipmentTab.Controls.Add(catalogHintLabel);
            equipmentTab.Controls.Add(searchBox);
            equipmentTab.Controls.Add(categoryFilter);
            equipmentTab.Controls.Add(addEquipmentButton);
            equipmentTab.Controls.Add(manageInventoryButton);
            equipmentTab.Controls.Add(equipmentGrid);
            equipmentTab.Controls.Add(equipmentCards);
            equipmentTab.Location = new Point(4, 29);
            equipmentTab.Name = "equipmentTab";
            equipmentTab.Size = new Size(1030, 647);
            equipmentTab.TabIndex = 1;
            equipmentTab.Text = "PC parts catalog";
            equipmentTab.UseVisualStyleBackColor = true;
            // 
            // catalogTitleLabel
            // 
            catalogTitleLabel.AutoSize = true;
            catalogTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            catalogTitleLabel.Location = new Point(20, 18);
            catalogTitleLabel.Name = "catalogTitleLabel";
            catalogTitleLabel.Size = new Size(235, 35);
            catalogTitleLabel.TabIndex = 0;
            catalogTitleLabel.Text = "PC parts inventory";
            // 
            // catalogHintLabel
            // 
            catalogHintLabel.AutoSize = true;
            catalogHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            catalogHintLabel.Location = new Point(22, 48);
            catalogHintLabel.Name = "catalogHintLabel";
            catalogHintLabel.Size = new Size(410, 20);
            catalogHintLabel.TabIndex = 1;
            catalogHintLabel.Text = "Search by part SKU, component, category, location, or status.";
            // 
            // searchBox
            // 
            searchBox.Location = new Point(22, 85);
            searchBox.Name = "searchBox";
            searchBox.PlaceholderText = "Search SKU, part, category...";
            searchBox.Size = new Size(285, 27);
            searchBox.TabIndex = 2;
            searchBox.TextChanged += SearchBox_TextChanged;
            // 
            // categoryFilter
            // 
            categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryFilter.Items.AddRange(new object[] { "All part categories", "CPU", "GPU", "Motherboard", "RAM", "Cooler", "SSD", "PSU", "PC Case", "Fans", "Peripherals" });
            categoryFilter.Location = new Point(318, 85);
            categoryFilter.Name = "categoryFilter";
            categoryFilter.Size = new Size(185, 28);
            categoryFilter.TabIndex = 3;
            categoryFilter.SelectedIndexChanged += SearchBox_TextChanged;
            // 
            // addEquipmentButton
            // 
            addEquipmentButton.BackColor = Color.FromArgb(235, 240, 247);
            addEquipmentButton.FlatAppearance.BorderSize = 0;
            addEquipmentButton.FlatStyle = FlatStyle.Flat;
            addEquipmentButton.ForeColor = Color.FromArgb(29, 45, 67);
            addEquipmentButton.Location = new Point(792, 82);
            addEquipmentButton.Name = "addEquipmentButton";
            addEquipmentButton.Size = new Size(190, 36);
            addEquipmentButton.TabIndex = 4;
            addEquipmentButton.Text = "+ Add PC part";
            addEquipmentButton.UseVisualStyleBackColor = false;
            addEquipmentButton.Click += AddEquipmentButton_Click;
            // 
            // manageInventoryButton
            // 
            manageInventoryButton.BackColor = Color.FromArgb(235, 240, 247);
            manageInventoryButton.FlatAppearance.BorderSize = 0;
            manageInventoryButton.FlatStyle = FlatStyle.Flat;
            manageInventoryButton.ForeColor = Color.FromArgb(29, 45, 67);
            manageInventoryButton.Location = new Point(585, 82);
            manageInventoryButton.Name = "manageInventoryButton";
            manageInventoryButton.Size = new Size(190, 36);
            manageInventoryButton.TabIndex = 5;
            manageInventoryButton.Text = "Inventory actions";
            manageInventoryButton.UseVisualStyleBackColor = false;
            manageInventoryButton.Click += ManageInventoryButton_Click;
            // 
            // equipmentGrid
            // 
            equipmentGrid.AllowUserToAddRows = false;
            equipmentGrid.AllowUserToDeleteRows = false;
            equipmentGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            equipmentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            equipmentGrid.BackgroundColor = Color.FromArgb(255, 255, 255);
            equipmentGrid.ColumnHeadersHeight = 29;
            equipmentGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12 });
            equipmentGrid.Location = new Point(20, 137);
            equipmentGrid.Name = "equipmentGrid";
            equipmentGrid.ReadOnly = true;
            equipmentGrid.RowHeadersVisible = false;
            equipmentGrid.RowHeadersWidth = 51;
            equipmentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            equipmentGrid.Size = new Size(970, 470);
            equipmentGrid.TabIndex = 6;
            equipmentGrid.Visible = false;
            // 
            // equipmentCards
            // 
            equipmentCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            equipmentCards.AutoScroll = true;
            equipmentCards.BackColor = Color.FromArgb(243, 246, 250);
            equipmentCards.Location = new Point(20, 137);
            equipmentCards.Name = "equipmentCards";
            equipmentCards.Padding = new Padding(8);
            equipmentCards.Size = new Size(970, 470);
            equipmentCards.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.MinimumWidth = 6;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.MinimumWidth = 6;
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // checkoutTab
            // 
            checkoutTab.Controls.Add(checkoutTitleLabel);
            checkoutTab.Controls.Add(checkoutHintLabel);
            checkoutTab.Controls.Add(checkoutButton);
            checkoutTab.Controls.Add(returnButton);
            checkoutTab.Controls.Add(checkoutGrid);
            checkoutTab.Location = new Point(4, 29);
            checkoutTab.Name = "checkoutTab";
            checkoutTab.Size = new Size(1030, 647);
            checkoutTab.TabIndex = 2;
            checkoutTab.Text = "POS sales";
            checkoutTab.UseVisualStyleBackColor = true;
            // 
            // checkoutTitleLabel
            // 
            checkoutTitleLabel.AutoSize = true;
            checkoutTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            checkoutTitleLabel.Location = new Point(20, 18);
            checkoutTitleLabel.Name = "checkoutTitleLabel";
            checkoutTitleLabel.Size = new Size(160, 35);
            checkoutTitleLabel.TabIndex = 0;
            checkoutTitleLabel.Text = "Point of sale";
            // 
            // checkoutHintLabel
            // 
            checkoutHintLabel.AutoSize = true;
            checkoutHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            checkoutHintLabel.Location = new Point(22, 48);
            checkoutHintLabel.Name = "checkoutHintLabel";
            checkoutHintLabel.Size = new Size(578, 20);
            checkoutHintLabel.TabIndex = 1;
            checkoutHintLabel.Text = "Process sales, buybacks, customer devices, and repair tickets from the shop workspace.";
            // 
            // checkoutButton
            // 
            checkoutButton.BackColor = Color.FromArgb(235, 240, 247);
            checkoutButton.FlatAppearance.BorderSize = 0;
            checkoutButton.FlatStyle = FlatStyle.Flat;
            checkoutButton.ForeColor = Color.FromArgb(29, 45, 67);
            checkoutButton.Location = new Point(22, 84);
            checkoutButton.Name = "checkoutButton";
            checkoutButton.Size = new Size(220, 38);
            checkoutButton.TabIndex = 2;
            checkoutButton.Text = "Issue selected part";
            checkoutButton.UseVisualStyleBackColor = false;
            checkoutButton.Click += CheckoutButton_Click;
            // 
            // returnButton
            // 
            returnButton.BackColor = Color.FromArgb(255, 255, 255);
            returnButton.FlatStyle = FlatStyle.Flat;
            returnButton.ForeColor = Color.FromArgb(29, 45, 67);
            returnButton.Location = new Point(254, 84);
            returnButton.Name = "returnButton";
            returnButton.Size = new Size(155, 38);
            returnButton.TabIndex = 3;
            returnButton.Text = "Record return";
            returnButton.UseVisualStyleBackColor = false;
            returnButton.Click += ReturnButton_Click;
            // 
            // checkoutGrid
            // 
            checkoutGrid.AllowUserToAddRows = false;
            checkoutGrid.AllowUserToDeleteRows = false;
            checkoutGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            checkoutGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            checkoutGrid.BackgroundColor = Color.FromArgb(255, 255, 255);
            checkoutGrid.ColumnHeadersHeight = 29;
            checkoutGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, dataGridViewTextBoxColumn17, dataGridViewTextBoxColumn18 });
            checkoutGrid.Location = new Point(20, 143);
            checkoutGrid.Name = "checkoutGrid";
            checkoutGrid.ReadOnly = true;
            checkoutGrid.RowHeadersVisible = false;
            checkoutGrid.RowHeadersWidth = 51;
            checkoutGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            checkoutGrid.Size = new Size(970, 462);
            checkoutGrid.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.MinimumWidth = 6;
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.MinimumWidth = 6;
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.MinimumWidth = 6;
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.MinimumWidth = 6;
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.MinimumWidth = 6;
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.MinimumWidth = 6;
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.ReadOnly = true;
            // 
            // maintenanceTab
            // 
            maintenanceTab.Controls.Add(maintenanceTitleLabel);
            maintenanceTab.Controls.Add(maintenanceHintLabel);
            maintenanceTab.Controls.Add(sendMaintenanceButton);
            maintenanceTab.Controls.Add(completeMaintenanceButton);
            maintenanceTab.Controls.Add(maintenanceGrid);
            maintenanceTab.Location = new Point(4, 29);
            maintenanceTab.Name = "maintenanceTab";
            maintenanceTab.Size = new Size(1030, 647);
            maintenanceTab.TabIndex = 3;
            maintenanceTab.Text = "Repair tickets";
            maintenanceTab.UseVisualStyleBackColor = true;
            // 
            // maintenanceTitleLabel
            // 
            maintenanceTitleLabel.AutoSize = true;
            maintenanceTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            maintenanceTitleLabel.Location = new Point(20, 18);
            maintenanceTitleLabel.Name = "maintenanceTitleLabel";
            maintenanceTitleLabel.Size = new Size(291, 35);
            maintenanceTitleLabel.TabIndex = 0;
            maintenanceTitleLabel.Text = "Customer repair tickets";
            // 
            // maintenanceHintLabel
            // 
            maintenanceHintLabel.AutoSize = true;
            maintenanceHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            maintenanceHintLabel.Location = new Point(22, 48);
            maintenanceHintLabel.Name = "maintenanceHintLabel";
            maintenanceHintLabel.Size = new Size(638, 20);
            maintenanceHintLabel.TabIndex = 1;
            maintenanceHintLabel.Text = "Intake customer devices, document diagnostics, approve quotes, and track jobs through pickup.";
            // 
            // sendMaintenanceButton
            // 
            sendMaintenanceButton.BackColor = Color.FromArgb(235, 240, 247);
            sendMaintenanceButton.FlatAppearance.BorderSize = 0;
            sendMaintenanceButton.FlatStyle = FlatStyle.Flat;
            sendMaintenanceButton.ForeColor = Color.FromArgb(29, 45, 67);
            sendMaintenanceButton.Location = new Point(22, 84);
            sendMaintenanceButton.Name = "sendMaintenanceButton";
            sendMaintenanceButton.Size = new Size(195, 38);
            sendMaintenanceButton.TabIndex = 2;
            sendMaintenanceButton.Text = "Report component repair";
            sendMaintenanceButton.UseVisualStyleBackColor = false;
            sendMaintenanceButton.Click += SendMaintenanceButton_Click;
            // 
            // completeMaintenanceButton
            // 
            completeMaintenanceButton.BackColor = Color.FromArgb(255, 255, 255);
            completeMaintenanceButton.FlatStyle = FlatStyle.Flat;
            completeMaintenanceButton.ForeColor = Color.FromArgb(29, 45, 67);
            completeMaintenanceButton.Location = new Point(230, 84);
            completeMaintenanceButton.Name = "completeMaintenanceButton";
            completeMaintenanceButton.Size = new Size(175, 38);
            completeMaintenanceButton.TabIndex = 3;
            completeMaintenanceButton.Text = "Complete selected";
            completeMaintenanceButton.UseVisualStyleBackColor = false;
            completeMaintenanceButton.Click += CompleteMaintenanceButton_Click;
            // 
            // maintenanceGrid
            // 
            maintenanceGrid.AllowUserToAddRows = false;
            maintenanceGrid.AllowUserToDeleteRows = false;
            maintenanceGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            maintenanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            maintenanceGrid.BackgroundColor = Color.FromArgb(255, 255, 255);
            maintenanceGrid.ColumnHeadersHeight = 29;
            maintenanceGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn19, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn21, dataGridViewTextBoxColumn22, dataGridViewTextBoxColumn23 });
            maintenanceGrid.Location = new Point(20, 143);
            maintenanceGrid.Name = "maintenanceGrid";
            maintenanceGrid.ReadOnly = true;
            maintenanceGrid.RowHeadersVisible = false;
            maintenanceGrid.RowHeadersWidth = 51;
            maintenanceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            maintenanceGrid.Size = new Size(970, 462);
            maintenanceGrid.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.MinimumWidth = 6;
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.MinimumWidth = 6;
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.MinimumWidth = 6;
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            dataGridViewTextBoxColumn21.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.MinimumWidth = 6;
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            dataGridViewTextBoxColumn22.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn23
            // 
            dataGridViewTextBoxColumn23.MinimumWidth = 6;
            dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            dataGridViewTextBoxColumn23.ReadOnly = true;
            // 
            // statusLabel
            // 
            statusLabel.Dock = DockStyle.Bottom;
            statusLabel.ForeColor = Color.FromArgb(110, 122, 137);
            statusLabel.Location = new Point(242, 822);
            statusLabel.Name = "statusLabel";
            statusLabel.Padding = new Padding(8, 0, 0, 0);
            statusLabel.Size = new Size(1078, 28);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "DEMO WORKSPACE | SAMPLE DATA RESETS ON CLOSE";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 237, 245);
            ClientSize = new Size(1320, 850);
            Controls.Add(workspaceTabs);
            Controls.Add(pageSubtitle);
            Controls.Add(pageTitle);
            Controls.Add(statusLabel);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1050, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CheckFix | PC Parts & Repair Inventory";
            sidebar.ResumeLayout(false);
            sidebar.PerformLayout();
            workspaceTabs.ResumeLayout(false);
            dashboardTab.ResumeLayout(false);
            dashboardTab.PerformLayout();
            availableCard.ResumeLayout(false);
            availableCard.PerformLayout();
            checkedOutCard.ResumeLayout(false);
            checkedOutCard.PerformLayout();
            maintenanceCard.ResumeLayout(false);
            maintenanceCard.PerformLayout();
            overdueCard.ResumeLayout(false);
            overdueCard.PerformLayout();
            ((ISupportInitialize)dashboardGrid).EndInit();
            equipmentTab.ResumeLayout(false);
            equipmentTab.PerformLayout();
            ((ISupportInitialize)equipmentGrid).EndInit();
            checkoutTab.ResumeLayout(false);
            checkoutTab.PerformLayout();
            ((ISupportInitialize)checkoutGrid).EndInit();
            maintenanceTab.ResumeLayout(false);
            maintenanceTab.PerformLayout();
            ((ISupportInitialize)maintenanceGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private NeumorphicButton navDashboard;
        private NeumorphicButton navEquipment;
        private NeumorphicButton navCheckouts;
        private NeumorphicButton navMaintenance;
        private NeumorphicButton navUsers;
        private NeumorphicButton navReturns;
        private NeumorphicButton navReports;
        private NeumorphicButton navPayments;
        private NeumorphicPanel availableCard;
        private NeumorphicPanel checkedOutCard;
        private NeumorphicPanel maintenanceCard;
        private NeumorphicPanel overdueCard;
        private NeumorphicButton addEquipmentButton;
        private NeumorphicButton manageInventoryButton;
        private NeumorphicButton checkoutButton;
        private NeumorphicButton returnButton;
        private NeumorphicButton sendMaintenanceButton;
        private NeumorphicButton completeMaintenanceButton;
    }
}












