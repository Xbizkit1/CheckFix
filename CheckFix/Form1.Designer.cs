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
<<<<<<< HEAD
=======
        private Button navDashboard = null;
        private Button navEquipment = null;
        private Button navCheckouts = null;
        private Button navMaintenance = null;
        private Button navUsers = null;
        private Button navReturns = null;
        private Button navReports = null;
        private Button navPayments = null;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        private Label pageTitle = null;
        private Label pageSubtitle = null;
        private TabControl workspaceTabs = null;
        private TabPage dashboardTab = null;
        private TabPage equipmentTab = null;
        private TabPage checkoutTab = null;
        private TabPage maintenanceTab = null;
<<<<<<< HEAD
=======
        private Panel availableCard = null;
        private Panel checkedOutCard = null;
        private Panel maintenanceCard = null;
        private Panel overdueCard = null;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
<<<<<<< HEAD
=======
        private Button addEquipmentButton = null;
        private Button manageInventoryButton = null;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        private DataGridView equipmentGrid = null;
        private FlowLayoutPanel equipmentCards = null;
        private Label checkoutTitleLabel = null;
        private Label checkoutHintLabel = null;
<<<<<<< HEAD
        private DataGridView checkoutGrid = null;
        private Label maintenanceTitleLabel = null;
        private Label maintenanceHintLabel = null;
=======
        private Button checkoutButton = null;
        private Button returnButton = null;
        private DataGridView checkoutGrid = null;
        private Label maintenanceTitleLabel = null;
        private Label maintenanceHintLabel = null;
        private Button sendMaintenanceButton = null;
        private Button completeMaintenanceButton = null;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
<<<<<<< HEAD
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
=======
            // Keep the navigation rail flat; the neumorphic panel painter adds a
            // large rounded inset that looks like an empty card around the menu.
            this.sidebar = new Panel();
            this.brandLabel = new Label();
            this.brandSubLabel = new Label();
            this.milestoneLabel = new Label();
            this.workspaceLabel = new Label();
            this.navDashboard = new NeumorphicButton();
            this.navEquipment = new NeumorphicButton();
            this.navCheckouts = new NeumorphicButton();
            this.navMaintenance = new NeumorphicButton();
            this.navUsers = new NeumorphicButton();
            this.navReturns = new NeumorphicButton();
            this.navReports = new NeumorphicButton();
            this.navPayments = new NeumorphicButton();
            this.pageTitle = new Label();
            this.pageSubtitle = new Label();
            this.workspaceTabs = new TabControl();
            this.dashboardTab = new TabPage();
            this.equipmentTab = new TabPage();
            this.checkoutTab = new TabPage();
            this.maintenanceTab = new TabPage();
            this.availableCard = new NeumorphicPanel();
            this.checkedOutCard = new NeumorphicPanel();
            this.maintenanceCard = new NeumorphicPanel();
            this.overdueCard = new NeumorphicPanel();
            this.availableValue = new Label();
            this.checkedOutValue = new Label();
            this.maintenanceValue = new Label();
            this.overdueValue = new Label();
            this.dashSectionLabel = new Label();
            this.dashHintLabel = new Label();
            this.dashboardGrid = new DataGridView();
            this.dashboardCards = new FlowLayoutPanel();
            this.catalogTitleLabel = new Label();
            this.catalogHintLabel = new Label();
            this.searchBox = new TextBox();
            this.categoryFilter = new ComboBox();
            this.addEquipmentButton = new NeumorphicButton();
            this.manageInventoryButton = new NeumorphicButton();
            this.equipmentGrid = new DataGridView();
            this.equipmentCards = new FlowLayoutPanel();
            this.checkoutTitleLabel = new Label();
            this.checkoutHintLabel = new Label();
            this.checkoutButton = new NeumorphicButton();
            this.returnButton = new NeumorphicButton();
            this.checkoutGrid = new DataGridView();
            this.maintenanceTitleLabel = new Label();
            this.maintenanceHintLabel = new Label();
            this.sendMaintenanceButton = new NeumorphicButton();
            this.completeMaintenanceButton = new NeumorphicButton();
            this.maintenanceGrid = new DataGridView();
            this.statusLabel = new Label();
            this.labelAvailable = new Label();
            this.labelCheckedOut = new Label();
            this.labelMaintenance = new Label();
            this.labelOverdue = new Label();
            ((ISupportInitialize)(this.dashboardGrid)).BeginInit();
            ((ISupportInitialize)(this.equipmentGrid)).BeginInit();
            ((ISupportInitialize)(this.checkoutGrid)).BeginInit();
            ((ISupportInitialize)(this.maintenanceGrid)).BeginInit();
            this.sidebar.SuspendLayout();
            this.workspaceTabs.SuspendLayout();
            this.dashboardTab.SuspendLayout();
            this.equipmentTab.SuspendLayout();
            this.checkoutTab.SuspendLayout();
            this.maintenanceTab.SuspendLayout();
            this.SuspendLayout();
            // Form
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 237, 245);
            this.ClientSize = new Size(1320, 850);
            this.MinimumSize = new Size(1050, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "CheckFix | PC Parts & Repair Inventory";
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            // Sidebar
            this.sidebar.BackColor = Color.FromArgb(232, 237, 245);
            this.sidebar.Dock = DockStyle.Left;
            this.sidebar.Size = new Size(218, 850);
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            this.brandLabel.ForeColor = NeumorphicTheme.Ink;
            this.brandLabel.Location = new Point(18, 22);
            this.brandLabel.Text = "CHECKFIX";
            this.brandSubLabel.AutoSize = true;
            this.brandSubLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.brandSubLabel.ForeColor = Color.FromArgb(150, 169, 192);
            this.brandSubLabel.Location = new Point(19, 53);
            this.brandSubLabel.Text = "PC PARTS • REPAIR WORKSHOP";
            this.milestoneLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.milestoneLabel.ForeColor = Color.FromArgb(91, 128, 178);
            this.milestoneLabel.Location = new Point(19, 106);
            this.milestoneLabel.Size = new Size(174, 43);
            this.milestoneLabel.Text = "RETAIL SALES\r\nREPAIR SERVICE";
            this.workspaceLabel.AutoSize = true;
            this.workspaceLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.workspaceLabel.ForeColor = Color.FromArgb(133, 151, 174);
            this.workspaceLabel.Location = new Point(19, 181);
            this.workspaceLabel.Text = "WORKSPACE";
            this.navDashboard.BackColor = Color.FromArgb(235, 240, 247);
            this.navDashboard.FlatStyle = FlatStyle.Flat;
            this.navDashboard.FlatAppearance.BorderSize = 0;
            this.navDashboard.ForeColor = NeumorphicTheme.Ink;
            this.navDashboard.Location = new Point(8, 211);
            this.navDashboard.Size = new Size(188, 38);
            this.navDashboard.Text = "Overview";
            this.navDashboard.TextAlign = ContentAlignment.MiddleLeft;
            this.navDashboard.Click += new EventHandler(this.navDashboard_Click);
            this.navEquipment.BackColor = Color.FromArgb(232, 237, 245);
            this.navEquipment.FlatStyle = FlatStyle.Flat;
            this.navEquipment.FlatAppearance.BorderSize = 0;
            this.navEquipment.ForeColor = NeumorphicTheme.Ink;
            this.navEquipment.Location = new Point(8, 258);
            this.navEquipment.Size = new Size(188, 38);
            this.navEquipment.Text = "PC parts catalog";
            this.navEquipment.TextAlign = ContentAlignment.MiddleLeft;
            this.navEquipment.Click += new EventHandler(this.navEquipment_Click);
            this.navCheckouts.BackColor = Color.FromArgb(232, 237, 245);
            this.navCheckouts.FlatStyle = FlatStyle.Flat;
            this.navCheckouts.FlatAppearance.BorderSize = 0;
            this.navCheckouts.ForeColor = NeumorphicTheme.Ink;
            this.navCheckouts.Location = new Point(8, 305);
            this.navCheckouts.Size = new Size(188, 38);
            this.navCheckouts.Text = "POS / sales";
            this.navCheckouts.TextAlign = ContentAlignment.MiddleLeft;
            this.navCheckouts.Click += new EventHandler(this.navCheckouts_Click);
            this.navMaintenance.BackColor = Color.FromArgb(232, 237, 245);
            this.navMaintenance.FlatStyle = FlatStyle.Flat;
            this.navMaintenance.FlatAppearance.BorderSize = 0;
            this.navMaintenance.ForeColor = NeumorphicTheme.Ink;
            this.navMaintenance.Location = new Point(8, 352);
            this.navMaintenance.Size = new Size(188, 38);
            this.navMaintenance.Text = "Repair tickets";
            this.navMaintenance.TextAlign = ContentAlignment.MiddleLeft;
            this.navMaintenance.Click += new EventHandler(this.navMaintenance_Click);
            this.navUsers.BackColor = Color.FromArgb(232, 237, 245);
            this.navUsers.FlatStyle = FlatStyle.Flat;
            this.navUsers.FlatAppearance.BorderSize = 0;
            this.navUsers.ForeColor = NeumorphicTheme.Ink;
            this.navUsers.Location = new Point(8, 399);
            this.navUsers.Size = new Size(188, 38);
            this.navUsers.Text = "Team accounts";
            this.navUsers.TextAlign = ContentAlignment.MiddleLeft;
            this.navUsers.Click += new EventHandler(this.navUsers_Click);
            this.navReturns.BackColor = Color.FromArgb(232, 237, 245);
            this.navReturns.FlatStyle = FlatStyle.Flat;
            this.navReturns.FlatAppearance.BorderSize = 0;
            this.navReturns.ForeColor = NeumorphicTheme.Ink;
            this.navReturns.Location = new Point(8, 446);
            this.navReturns.Size = new Size(188, 38);
            this.navReturns.Text = "Customers / devices";
            this.navReturns.TextAlign = ContentAlignment.MiddleLeft;
            this.navReturns.Click += new EventHandler(this.navReturns_Click);
            this.navReports.BackColor = Color.FromArgb(232, 237, 245);
            this.navReports.FlatStyle = FlatStyle.Flat;
            this.navReports.FlatAppearance.BorderSize = 0;
            this.navReports.ForeColor = NeumorphicTheme.Ink;
            this.navReports.Location = new Point(8, 493);
            this.navReports.Size = new Size(188, 38);
            this.navReports.Text = "Reports";
            this.navReports.TextAlign = ContentAlignment.MiddleLeft;
            this.navReports.Click += new EventHandler(this.navReports_Click);
            this.navPayments.BackColor = Color.FromArgb(232, 237, 245);
            this.navPayments.FlatStyle = FlatStyle.Flat;
            this.navPayments.FlatAppearance.BorderSize = 0;
            this.navPayments.ForeColor = NeumorphicTheme.Ink;
            this.navPayments.Location = new Point(8, 540);
            this.navPayments.Size = new Size(188, 38);
            this.navPayments.Text = "Buybacks / trade-ins";
            this.navPayments.TextAlign = ContentAlignment.MiddleLeft;
            this.navPayments.Click += new EventHandler(this.navPayments_Click);
            this.sidebar.Controls.Add(this.brandLabel);
            this.sidebar.Controls.Add(this.brandSubLabel);
            this.sidebar.Controls.Add(this.milestoneLabel);
            this.sidebar.Controls.Add(this.workspaceLabel);
            this.sidebar.Controls.Add(this.navDashboard);
            this.sidebar.Controls.Add(this.navEquipment);
            this.sidebar.Controls.Add(this.navCheckouts);
            this.sidebar.Controls.Add(this.navMaintenance);
            this.sidebar.Controls.Add(this.navUsers);
            this.sidebar.Controls.Add(this.navReturns);
            this.sidebar.Controls.Add(this.navReports);
            this.sidebar.Controls.Add(this.navPayments);
            // Page header
            this.pageTitle.AutoSize = true;
            this.pageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            this.pageTitle.ForeColor = Color.FromArgb(26, 43, 66);
            this.pageTitle.Location = new Point(255, 24);
            this.pageTitle.Text = "Retail and repair overview";
            this.pageSubtitle.AutoSize = true;
            this.pageSubtitle.ForeColor = Color.FromArgb(105, 119, 137);
            this.pageSubtitle.Location = new Point(258, 62);
            this.pageSubtitle.Text = "Track components, stock, assigned parts, and repair status.";
            this.statusLabel.Dock = DockStyle.Bottom;
            this.statusLabel.ForeColor = Color.FromArgb(110, 122, 137);
            this.statusLabel.Height = 28;
            this.statusLabel.Padding = new Padding(8, 0, 0, 0);
            this.statusLabel.Text = "DEMO WORKSPACE | SAMPLE DATA RESETS ON CLOSE";
            this.statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // Tabs
            this.workspaceTabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.workspaceTabs.Location = new Point(248, 103);
            this.workspaceTabs.Size = new Size(1038, 680);
            this.workspaceTabs.Controls.Add(this.dashboardTab);
            this.workspaceTabs.Controls.Add(this.equipmentTab);
            this.workspaceTabs.Controls.Add(this.checkoutTab);
            this.workspaceTabs.Controls.Add(this.maintenanceTab);
            this.workspaceTabs.SelectedIndexChanged += new EventHandler(this.workspaceTabs_SelectedIndexChanged);
            this.dashboardTab.Text = "Overview";
            this.dashboardTab.UseVisualStyleBackColor = true;
            this.equipmentTab.Text = "PC parts catalog";
            this.equipmentTab.UseVisualStyleBackColor = true;
            this.checkoutTab.Text = "POS sales";
            this.checkoutTab.UseVisualStyleBackColor = true;
            this.maintenanceTab.Text = "Repair tickets";
            this.maintenanceTab.UseVisualStyleBackColor = true;
            // Dashboard metrics
            this.availableCard.BackColor = NeumorphicTheme.Surface;
            this.availableCard.BorderStyle = BorderStyle.None;
            this.availableCard.Location = new Point(20, 22);
            this.availableCard.Size = new Size(225, 122);
            this.checkedOutCard.BackColor = NeumorphicTheme.Surface;
            this.checkedOutCard.BorderStyle = BorderStyle.None;
            this.checkedOutCard.Location = new Point(265, 22);
            this.checkedOutCard.Size = new Size(225, 122);
            this.maintenanceCard.BackColor = NeumorphicTheme.Surface;
            this.maintenanceCard.BorderStyle = BorderStyle.None;
            this.maintenanceCard.Location = new Point(510, 22);
            this.maintenanceCard.Size = new Size(225, 122);
            this.overdueCard.BackColor = NeumorphicTheme.Surface;
            this.overdueCard.BorderStyle = BorderStyle.None;
            this.overdueCard.Location = new Point(755, 22);
            this.overdueCard.Size = new Size(225, 122);
            this.availableValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
            this.availableValue.ForeColor = Color.FromArgb(27, 139, 111);
            this.availableValue.Location = new Point(15, 42);
            this.availableValue.Size = new Size(190, 50);
            this.availableValue.Text = "0";
            this.checkedOutValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
            this.checkedOutValue.ForeColor = Color.FromArgb(91, 128, 178);
            this.checkedOutValue.Location = new Point(15, 42);
            this.checkedOutValue.Size = new Size(190, 50);
            this.checkedOutValue.Text = "0";
            this.maintenanceValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
            this.maintenanceValue.ForeColor = Color.FromArgb(213, 137, 42);
            this.maintenanceValue.Location = new Point(15, 42);
            this.maintenanceValue.Size = new Size(190, 50);
            this.maintenanceValue.Text = "0";
            this.overdueValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
            this.overdueValue.ForeColor = Color.FromArgb(195, 74, 74);
            this.overdueValue.Location = new Point(15, 42);
            this.overdueValue.Size = new Size(190, 50);
            this.overdueValue.Text = "0";
            this.labelAvailable.AutoSize = true;
            this.labelAvailable.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelAvailable.ForeColor = Color.FromArgb(112, 125, 142);
            this.labelAvailable.Location = new Point(16, 15);
            this.labelAvailable.Text = "UNITS IN STOCK";
            this.availableCard.Controls.Add(this.labelAvailable);
            this.checkedOutCard.Controls.Add(this.labelCheckedOut);
            this.availableCard.Controls.Add(this.availableValue);
            this.checkedOutCard.Controls.Add(labelCheckedOut);
            this.labelCheckedOut.AutoSize = true;
            this.labelCheckedOut.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelCheckedOut.ForeColor = Color.FromArgb(112, 125, 142);
            this.labelCheckedOut.Location = new Point(16, 15);
            this.labelCheckedOut.Text = "SALES TODAY";
            this.checkedOutCard.Controls.Add(this.checkedOutValue);
            this.labelMaintenance.AutoSize = true;
            this.labelMaintenance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelMaintenance.ForeColor = Color.FromArgb(112, 125, 142);
            this.labelMaintenance.Location = new Point(16, 15);
            this.labelMaintenance.Text = "ACTIVE REPAIRS";
            this.maintenanceCard.Controls.Add(this.labelMaintenance);
            this.maintenanceCard.Controls.Add(this.maintenanceValue);
            this.labelOverdue.AutoSize = true;
            this.labelOverdue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelOverdue.ForeColor = Color.FromArgb(112, 125, 142);
            this.labelOverdue.Location = new Point(16, 15);
            this.labelOverdue.Text = "LOW STOCK ALERTS";
            this.overdueCard.Controls.Add(this.labelOverdue);
            this.overdueCard.Controls.Add(this.overdueValue);
            this.dashSectionLabel.AutoSize = true;
            this.dashSectionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.dashSectionLabel.ForeColor = Color.FromArgb(36, 52, 73);
            this.dashSectionLabel.Location = new Point(22, 166);
            this.dashSectionLabel.Text = "Shop inventory";
            this.dashHintLabel.AutoSize = true;
            this.dashHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            this.dashHintLabel.Location = new Point(22, 192);
            this.dashHintLabel.Text = "CPU, GPU, motherboard, memory, cooling, storage, and power";
            this.dashboardGrid.AllowUserToAddRows = false;
            this.dashboardGrid.AllowUserToDeleteRows = false;
            this.dashboardGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dashboardGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dashboardGrid.AutoGenerateColumns = false;
            this.dashboardGrid.Columns.AddRange(new DataGridViewColumn[] { new DataGridViewTextBoxColumn { Name = "AssetTag", DataPropertyName = "AssetTag", HeaderText = "PART SKU" }, new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "COMPONENT" }, new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "CATEGORY" }, new DataGridViewTextBoxColumn { Name = "Location", DataPropertyName = "Location", HeaderText = "SHELF" }, new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "STATUS" } });
            this.dashboardGrid.BackgroundColor = NeumorphicTheme.Surface;
            this.dashboardGrid.Location = new Point(20, 222);
            this.dashboardGrid.ReadOnly = true;
            this.dashboardGrid.RowHeadersVisible = false;
            this.dashboardGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dashboardGrid.Size = new Size(970, 385);
            this.dashboardGrid.Visible = false;
            this.dashboardCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dashboardCards.AutoScroll = true;
            this.dashboardCards.BackColor = NeumorphicTheme.Canvas;
            this.dashboardCards.FlowDirection = FlowDirection.LeftToRight;
            this.dashboardCards.Location = new Point(20, 222);
            this.dashboardCards.Padding = new Padding(8);
            this.dashboardCards.Size = new Size(970, 385);
            this.dashboardCards.WrapContents = true;
            this.dashboardTab.Controls.Add(this.availableCard);
            this.dashboardTab.Controls.Add(this.checkedOutCard);
            this.dashboardTab.Controls.Add(this.maintenanceCard);
            this.dashboardTab.Controls.Add(this.overdueCard);
            this.dashboardTab.Controls.Add(this.dashSectionLabel);
            this.dashboardTab.Controls.Add(this.dashHintLabel);
            this.dashboardTab.Controls.Add(this.dashboardGrid);
            this.dashboardTab.Controls.Add(this.dashboardCards);
            // PC parts catalog
            this.catalogTitleLabel.AutoSize = true;
            this.catalogTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            this.catalogTitleLabel.Location = new Point(20, 18);
            this.catalogTitleLabel.Text = "PC parts inventory";
            this.catalogHintLabel.AutoSize = true;
            this.catalogHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            this.catalogHintLabel.Location = new Point(22, 48);
            this.catalogHintLabel.Text = "Search by part SKU, component, category, location, or status.";
            this.searchBox.Location = new Point(22, 85);
            this.searchBox.Size = new Size(285, 30);
            this.searchBox.PlaceholderText = "Search SKU, part, category...";
            this.searchBox.TextChanged += new EventHandler(this.SearchBox_TextChanged);
            this.categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.categoryFilter.Location = new Point(318, 85);
            this.categoryFilter.Size = new Size(185, 30);
            this.categoryFilter.Items.AddRange(new object[] { "All part categories", "CPU", "GPU", "Motherboard", "RAM", "Cooler", "SSD", "PSU", "PC Case", "Fans", "Peripherals" });
            this.categoryFilter.SelectedIndex = 0;
            this.categoryFilter.SelectedIndexChanged += new EventHandler(this.SearchBox_TextChanged);
            this.addEquipmentButton.BackColor = Color.FromArgb(235, 240, 247);
            this.addEquipmentButton.FlatStyle = FlatStyle.Flat;
            this.addEquipmentButton.FlatAppearance.BorderSize = 0;
            this.addEquipmentButton.ForeColor = NeumorphicTheme.Ink;
            this.addEquipmentButton.Location = new Point(792, 82);
            this.addEquipmentButton.Size = new Size(190, 36);
            this.addEquipmentButton.Text = "+ Add PC part";
            this.addEquipmentButton.Click += new EventHandler(this.AddEquipmentButton_Click);
            this.manageInventoryButton.BackColor = Color.FromArgb(235, 240, 247);
            this.manageInventoryButton.FlatStyle = FlatStyle.Flat;
            this.manageInventoryButton.FlatAppearance.BorderSize = 0;
            this.manageInventoryButton.ForeColor = NeumorphicTheme.Ink;
            this.manageInventoryButton.Location = new Point(585, 82);
            this.manageInventoryButton.Size = new Size(190, 36);
            this.manageInventoryButton.Text = "Inventory actions";
            this.manageInventoryButton.Click += new EventHandler(this.ManageInventoryButton_Click);
            this.equipmentGrid.AllowUserToAddRows = false;
            this.equipmentGrid.AllowUserToDeleteRows = false;
            this.equipmentGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.equipmentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.equipmentGrid.AutoGenerateColumns = false;
            this.equipmentGrid.Columns.AddRange(new DataGridViewColumn[] { new DataGridViewTextBoxColumn { Name = "AssetTag", DataPropertyName = "AssetTag", HeaderText = "PART SKU" }, new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "COMPONENT" }, new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "CATEGORY" }, new DataGridViewTextBoxColumn { Name = "Brand", DataPropertyName = "Brand", HeaderText = "BRAND" }, new DataGridViewTextBoxColumn { Name = "Model", DataPropertyName = "Model", HeaderText = "MODEL" }, new DataGridViewTextBoxColumn { Name = "Location", DataPropertyName = "Location", HeaderText = "SHELF" }, new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "STATUS" } });
            this.equipmentGrid.BackgroundColor = NeumorphicTheme.Surface;
            this.equipmentGrid.Location = new Point(20, 137);
            this.equipmentGrid.ReadOnly = true;
            this.equipmentGrid.RowHeadersVisible = false;
            this.equipmentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.equipmentGrid.Size = new Size(970, 470);
            this.equipmentGrid.Visible = false;
            this.equipmentCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.equipmentCards.AutoScroll = true;
            this.equipmentCards.BackColor = NeumorphicTheme.Canvas;
            this.equipmentCards.FlowDirection = FlowDirection.LeftToRight;
            this.equipmentCards.Location = new Point(20, 137);
            this.equipmentCards.Padding = new Padding(8);
            this.equipmentCards.Size = new Size(970, 470);
            this.equipmentCards.WrapContents = true;
            this.equipmentTab.Controls.Add(this.catalogTitleLabel);
            this.equipmentTab.Controls.Add(this.catalogHintLabel);
            this.equipmentTab.Controls.Add(this.searchBox);
            this.equipmentTab.Controls.Add(this.categoryFilter);
            this.equipmentTab.Controls.Add(this.addEquipmentButton);
            this.equipmentTab.Controls.Add(this.manageInventoryButton);
            this.equipmentTab.Controls.Add(this.equipmentGrid);
            this.equipmentTab.Controls.Add(this.equipmentCards);
            // Checkout and returns
            this.checkoutTitleLabel.AutoSize = true;
            this.checkoutTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            this.checkoutTitleLabel.Location = new Point(20, 18);
            this.checkoutTitleLabel.Text = "Point of sale";
            this.checkoutHintLabel.AutoSize = true;
            this.checkoutHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            this.checkoutHintLabel.Location = new Point(22, 48);
            this.checkoutHintLabel.Text = "Process sales, buybacks, customer devices, and repair tickets from the shop workspace.";
            this.checkoutButton.BackColor = Color.FromArgb(235, 240, 247);
            this.checkoutButton.FlatStyle = FlatStyle.Flat;
            this.checkoutButton.FlatAppearance.BorderSize = 0;
            this.checkoutButton.ForeColor = NeumorphicTheme.Ink;
            this.checkoutButton.Location = new Point(22, 84);
            this.checkoutButton.Size = new Size(220, 38);
            this.checkoutButton.Text = "Issue selected part";
            this.checkoutButton.Click += new EventHandler(this.CheckoutButton_Click);
            this.returnButton.Location = new Point(254, 84);
            this.returnButton.Size = new Size(155, 38);
            this.returnButton.Text = "Record return";
            this.returnButton.Click += new EventHandler(this.ReturnButton_Click);
            this.checkoutGrid.AllowUserToAddRows = false;
            this.checkoutGrid.AllowUserToDeleteRows = false;
            this.checkoutGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.checkoutGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.checkoutGrid.AutoGenerateColumns = false;
            this.checkoutGrid.Columns.AddRange(new DataGridViewColumn[] { new DataGridViewTextBoxColumn { Name = "AssetTag", DataPropertyName = "AssetTag", HeaderText = "PART SKU" }, new DataGridViewTextBoxColumn { Name = "Equipment", DataPropertyName = "Equipment", HeaderText = "COMPONENT" }, new DataGridViewTextBoxColumn { Name = "Borrower", DataPropertyName = "Borrower", HeaderText = "ASSIGNED TO" }, new DataGridViewTextBoxColumn { Name = "CheckoutDate", DataPropertyName = "CheckoutDate", HeaderText = "ISSUED" }, new DataGridViewTextBoxColumn { Name = "DueDate", DataPropertyName = "DueDate", HeaderText = "DUE" }, new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "STATUS" } });
            this.checkoutGrid.BackgroundColor = NeumorphicTheme.Surface;
            this.checkoutGrid.Location = new Point(20, 143);
            this.checkoutGrid.ReadOnly = true;
            this.checkoutGrid.RowHeadersVisible = false;
            this.checkoutGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.checkoutGrid.Size = new Size(970, 462);
            this.checkoutTab.Controls.Add(this.checkoutTitleLabel);
            this.checkoutTab.Controls.Add(this.checkoutHintLabel);
            this.checkoutTab.Controls.Add(this.checkoutButton);
            this.checkoutTab.Controls.Add(this.returnButton);
            this.checkoutTab.Controls.Add(this.checkoutGrid);
            // Part repair
            this.maintenanceTitleLabel.AutoSize = true;
            this.maintenanceTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            this.maintenanceTitleLabel.Location = new Point(20, 18);
            this.maintenanceTitleLabel.Text = "Customer repair tickets";
            this.maintenanceHintLabel.AutoSize = true;
            this.maintenanceHintLabel.ForeColor = Color.FromArgb(112, 125, 142);
            this.maintenanceHintLabel.Location = new Point(22, 48);
            this.maintenanceHintLabel.Text = "Intake customer devices, document diagnostics, approve quotes, and track jobs through pickup.";
            this.sendMaintenanceButton.BackColor = Color.FromArgb(235, 240, 247);
            this.sendMaintenanceButton.FlatStyle = FlatStyle.Flat;
            this.sendMaintenanceButton.FlatAppearance.BorderSize = 0;
            this.sendMaintenanceButton.ForeColor = NeumorphicTheme.Ink;
            this.sendMaintenanceButton.Location = new Point(22, 84);
            this.sendMaintenanceButton.Size = new Size(195, 38);
            this.sendMaintenanceButton.Text = "Report component repair";
            this.sendMaintenanceButton.Click += new EventHandler(this.SendMaintenanceButton_Click);
            this.completeMaintenanceButton.Location = new Point(230, 84);
            this.completeMaintenanceButton.Size = new Size(175, 38);
            this.completeMaintenanceButton.Text = "Complete selected";
            this.completeMaintenanceButton.Click += new EventHandler(this.CompleteMaintenanceButton_Click);
            this.maintenanceGrid.AllowUserToAddRows = false;
            this.maintenanceGrid.AllowUserToDeleteRows = false;
            this.maintenanceGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.maintenanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.maintenanceGrid.AutoGenerateColumns = false;
            this.maintenanceGrid.Columns.AddRange(new DataGridViewColumn[] { new DataGridViewTextBoxColumn { Name = "AssetTag", DataPropertyName = "AssetTag", HeaderText = "PART SKU" }, new DataGridViewTextBoxColumn { Name = "Equipment", DataPropertyName = "Equipment", HeaderText = "COMPONENT" }, new DataGridViewTextBoxColumn { Name = "Issue", DataPropertyName = "Issue", HeaderText = "REPORTED FAULT" }, new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "STATUS" }, new DataGridViewTextBoxColumn { Name = "ReportedOn", DataPropertyName = "ReportedOn", HeaderText = "REPORTED" } });
            this.maintenanceGrid.BackgroundColor = NeumorphicTheme.Surface;
            this.maintenanceGrid.Location = new Point(20, 143);
            this.maintenanceGrid.ReadOnly = true;
            this.maintenanceGrid.RowHeadersVisible = false;
            this.maintenanceGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.maintenanceGrid.Size = new Size(970, 462);
            this.maintenanceTab.Controls.Add(this.maintenanceTitleLabel);
            this.maintenanceTab.Controls.Add(this.maintenanceHintLabel);
            this.maintenanceTab.Controls.Add(this.sendMaintenanceButton);
            this.maintenanceTab.Controls.Add(this.completeMaintenanceButton);
            this.maintenanceTab.Controls.Add(this.maintenanceGrid);
            // Add controls to form
            this.Controls.Add(this.workspaceTabs);
            this.Controls.Add(this.pageSubtitle);
            this.Controls.Add(this.pageTitle);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.sidebar);
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.workspaceTabs.ResumeLayout(false);
            this.dashboardTab.ResumeLayout(false);
            this.dashboardTab.PerformLayout();
            this.equipmentTab.ResumeLayout(false);
            this.equipmentTab.PerformLayout();
            this.checkoutTab.ResumeLayout(false);
            this.checkoutTab.PerformLayout();
            this.maintenanceTab.ResumeLayout(false);
            this.maintenanceTab.PerformLayout();
            ((ISupportInitialize)(this.dashboardGrid)).EndInit();
            ((ISupportInitialize)(this.equipmentGrid)).EndInit();
            ((ISupportInitialize)(this.checkoutGrid)).EndInit();
            ((ISupportInitialize)(this.maintenanceGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }
}












