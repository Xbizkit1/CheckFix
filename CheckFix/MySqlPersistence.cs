using MySqlConnector;
using System.Data;
using CheckFix.Helpers;

namespace CheckFix;

/// <summary>Optional MySQL persistence for the CheckFix desktop prototype.</summary>
public static class MySqlPersistence
{
    private static string? connectionString;
    public static bool IsReady { get; private set; }
    public static bool IsConfigured => !string.IsNullOrWhiteSpace(connectionString ?? Environment.GetEnvironmentVariable("CHECKFIX_MYSQL"));

    private static MySqlConnection CreateConnection()
    {
        return connectionString == null ? MySqlHelpers.CreateConnection() : new MySqlConnection(connectionString);
    }

    public static void SetConnectionString(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Connection string is required.", nameof(value));
        connectionString = value.Trim();
    }

    internal static void MarkReady(bool ready) => IsReady = ready;

    public static async Task SaveIfReadyAsync()
    {
        if (IsReady) await SaveAsync();
    }

    public static async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using MySqlCommand command = new("SELECT 1", connection);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 1;
    }

<<<<<<< HEAD
    public static async Task CreateInitialManagerAsync(UserAccount account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        if (account.Role != "Admin / Shop Manager")
            throw new ArgumentException("The first account must be a shop manager.", nameof(account));

        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using MySqlCommand count = new("SELECT COUNT(*) FROM users", connection);
        if (Convert.ToInt32(await count.ExecuteScalarAsync(cancellationToken)) != 0)
            throw new InvalidOperationException("A staff account already exists. Sign in with an existing manager account.");

        await using MySqlCommand insert = new(
            "INSERT INTO users (user_id,username,display_name,role,department,borrower_id,is_active,password_salt,password_hash) VALUES (@id,@username,@name,@role,@department,@borrower,TRUE,@salt,@hash)", connection);
        insert.Parameters.AddWithValue("@id", account.UserId);
        insert.Parameters.AddWithValue("@username", account.Username);
        insert.Parameters.AddWithValue("@name", account.DisplayName);
        insert.Parameters.AddWithValue("@role", account.Role);
        insert.Parameters.AddWithValue("@department", account.Department);
        insert.Parameters.AddWithValue("@borrower", account.BorrowerId);
        insert.Parameters.AddWithValue("@salt", account.PasswordSaltBase64);
        insert.Parameters.AddWithValue("@hash", account.PasswordHashBase64);
        await insert.ExecuteNonQueryAsync(cancellationToken);
        CheckFixStore.Users.Add(account);
    }

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public static async Task InitializeSchemaAsync(CancellationToken cancellationToken = default)
    {
        string[] schema =
        [
            "CREATE TABLE IF NOT EXISTS app_settings (setting_key VARCHAR(80) PRIMARY KEY, setting_value VARCHAR(255) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS users (user_id VARCHAR(40) PRIMARY KEY, username VARCHAR(100) NOT NULL UNIQUE, display_name VARCHAR(160) NOT NULL, role VARCHAR(80) NOT NULL, department VARCHAR(160) NOT NULL, borrower_id VARCHAR(40) NOT NULL, is_active BOOLEAN NOT NULL, password_salt VARCHAR(100) NOT NULL, password_hash VARCHAR(150) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS borrowers (borrower_id VARCHAR(40) PRIMARY KEY, full_name VARCHAR(160) NOT NULL, department VARCHAR(160) NOT NULL, email VARCHAR(254) NOT NULL, phone VARCHAR(60) NOT NULL, borrowing_limit INT NOT NULL, is_active BOOLEAN NOT NULL, suspension_reason VARCHAR(500) NOT NULL, has_unresolved_damage BOOLEAN NOT NULL)",
            "CREATE TABLE IF NOT EXISTS parts (asset_tag VARCHAR(60) PRIMARY KEY, name VARCHAR(200) NOT NULL, description TEXT NOT NULL, category VARCHAR(80) NOT NULL, brand VARCHAR(100) NOT NULL, model VARCHAR(120) NOT NULL, serial_number VARCHAR(120) NOT NULL, purchase_date DATE NOT NULL, cost DECIMAL(12,2) NOT NULL, warranty_expiry VARCHAR(80) NOT NULL, location VARCHAR(160) NOT NULL, item_condition VARCHAR(80) NOT NULL, status VARCHAR(40) NOT NULL, quantity INT NOT NULL, photo_path TEXT NOT NULL, adjustment_reason TEXT NOT NULL, retail_price DECIMAL(12,2) NOT NULL DEFAULT 0, reorder_threshold INT NOT NULL DEFAULT 2, key_specs TEXT NULL, serial_numbers TEXT NULL)",
            "CREATE TABLE IF NOT EXISTS reservations (request_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, borrower_id VARCHAR(40) NOT NULL, pickup_date DATE NOT NULL, return_date DATE NOT NULL, status VARCHAR(40) NOT NULL, quantity INT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS checkouts (checkout_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, borrower_id VARCHAR(40) NOT NULL, checkout_date DATE NOT NULL, due_date DATE NOT NULL, issuing_staff VARCHAR(160) NOT NULL, checkout_condition VARCHAR(100) NOT NULL, reservation_id VARCHAR(40) NOT NULL, quantity INT NOT NULL, status VARCHAR(40) NOT NULL, return_date DATE NULL, return_condition VARCHAR(100) NOT NULL, accessories TEXT NOT NULL, issue_notes TEXT NOT NULL, return_photo_path TEXT NOT NULL, issue_resolution TEXT NOT NULL, penalty DECIMAL(12,2) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS payments (payment_id VARCHAR(40) PRIMARY KEY, checkout_id VARCHAR(40) NOT NULL, amount DECIMAL(12,2) NOT NULL, payment_method VARCHAR(40) NOT NULL, received_by VARCHAR(160) NOT NULL, payment_date DATETIME NOT NULL, note TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS inventory_events (event_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, event_type VARCHAR(40) NOT NULL, quantity_delta INT NOT NULL, from_location VARCHAR(160) NOT NULL, to_location VARCHAR(160) NOT NULL, reason TEXT NOT NULL, recorded_by VARCHAR(160) NOT NULL, recorded_at DATETIME NOT NULL)",
            "CREATE TABLE IF NOT EXISTS reminders (reminder_id VARCHAR(40) PRIMARY KEY, checkout_id VARCHAR(40) NOT NULL, recorded_at DATETIME NOT NULL, recorded_by VARCHAR(160) NOT NULL, method VARCHAR(40) NOT NULL, details TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS work_orders (work_order_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, issue TEXT NOT NULL, assigned_to VARCHAR(160) NOT NULL, reported_on DATE NOT NULL, scheduled_date DATE NULL, completed_date DATE NULL, status VARCHAR(40) NOT NULL, cost DECIMAL(12,2) NOT NULL, work_performed TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS customers (customer_id VARCHAR(40) PRIMARY KEY, name VARCHAR(160) NOT NULL, email VARCHAR(254) NOT NULL, phone VARCHAR(60) NOT NULL, store_credit DECIMAL(12,2) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS customer_devices (device_id VARCHAR(40) PRIMARY KEY, customer_id VARCHAR(40) NOT NULL, device_type VARCHAR(60) NOT NULL, make VARCHAR(120) NOT NULL, model VARCHAR(120) NOT NULL, serial_number VARCHAR(120) NOT NULL, specs TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS retail_sales (sale_id VARCHAR(40) PRIMARY KEY, customer_id VARCHAR(40) NOT NULL, cashier VARCHAR(160) NOT NULL, payment_method VARCHAR(40) NOT NULL, subtotal DECIMAL(12,2) NOT NULL, discount DECIMAL(12,2) NOT NULL, tax DECIMAL(12,2) NOT NULL, sold_at DATETIME NOT NULL)",
            "CREATE TABLE IF NOT EXISTS sale_items (sale_item_id VARCHAR(40) PRIMARY KEY, sale_id VARCHAR(40) NOT NULL, sku VARCHAR(60) NOT NULL, serial_number VARCHAR(120) NOT NULL, quantity INT NOT NULL, unit_price DECIMAL(12,2) NOT NULL, warranty_expires VARCHAR(80) NOT NULL, unit_cost DECIMAL(12,2) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS buybacks (buyback_id VARCHAR(40) PRIMARY KEY, customer_id VARCHAR(40) NOT NULL, staff VARCHAR(160) NOT NULL, total_value DECIMAL(12,2) NOT NULL, payout_type VARCHAR(40) NOT NULL, bought_at DATETIME NOT NULL)",
            "CREATE TABLE IF NOT EXISTS buyback_items (item_id VARCHAR(40) PRIMARY KEY, buyback_id VARCHAR(40) NOT NULL, name VARCHAR(200) NOT NULL, category VARCHAR(80) NOT NULL, serial_number VARCHAR(120) NOT NULL, item_condition VARCHAR(80) NOT NULL, value DECIMAL(12,2) NOT NULL, tested BOOLEAN NOT NULL)",
<<<<<<< HEAD
            "CREATE TABLE IF NOT EXISTS repair_tickets (ticket_id VARCHAR(40) PRIMARY KEY, customer_id VARCHAR(40) NOT NULL, device_id VARCHAR(40) NOT NULL, symptoms TEXT NOT NULL, intake_condition TEXT NOT NULL, accessories TEXT NOT NULL, diagnostic_fee DECIMAL(12,2) NOT NULL, technician VARCHAR(160) NOT NULL, status VARCHAR(40) NOT NULL, approval_status VARCHAR(40) NOT NULL, findings TEXT NOT NULL, labor_hours DECIMAL(8,2) NOT NULL, labor_rate DECIMAL(12,2) NOT NULL, approved_estimate DECIMAL(12,2) NOT NULL, parts_allocated BOOLEAN NOT NULL, payment_complete BOOLEAN NOT NULL, created_at DATETIME NOT NULL, test_checklist TEXT NOT NULL, quote_approval_by VARCHAR(160) NOT NULL DEFAULT '', quote_approval_channel VARCHAR(40) NOT NULL DEFAULT '', quote_approval_note TEXT NULL, quote_approval_at DATETIME NULL, amount_paid DECIMAL(12,2) NOT NULL DEFAULT 0, payment_method VARCHAR(40) NOT NULL DEFAULT '', paid_at DATETIME NULL, invoice_number VARCHAR(40) NOT NULL DEFAULT '', service_warranty_expires DATE NULL, completed_at DATETIME NULL, due_date DATE NULL, work_notes TEXT NULL)",
=======
            "CREATE TABLE IF NOT EXISTS repair_tickets (ticket_id VARCHAR(40) PRIMARY KEY, customer_id VARCHAR(40) NOT NULL, device_id VARCHAR(40) NOT NULL, symptoms TEXT NOT NULL, intake_condition TEXT NOT NULL, accessories TEXT NOT NULL, diagnostic_fee DECIMAL(12,2) NOT NULL, technician VARCHAR(160) NOT NULL, status VARCHAR(40) NOT NULL, approval_status VARCHAR(40) NOT NULL, findings TEXT NOT NULL, labor_hours DECIMAL(8,2) NOT NULL, labor_rate DECIMAL(12,2) NOT NULL, approved_estimate DECIMAL(12,2) NOT NULL, parts_allocated BOOLEAN NOT NULL, payment_complete BOOLEAN NOT NULL, created_at DATETIME NOT NULL, test_checklist TEXT NOT NULL, quote_approval_by VARCHAR(160) NOT NULL DEFAULT '', quote_approval_channel VARCHAR(40) NOT NULL DEFAULT '', quote_approval_note TEXT NULL, quote_approval_at DATETIME NULL, amount_paid DECIMAL(12,2) NOT NULL DEFAULT 0, payment_method VARCHAR(40) NOT NULL DEFAULT '', paid_at DATETIME NULL, invoice_number VARCHAR(40) NOT NULL DEFAULT '', service_warranty_expires DATE NULL, completed_at DATETIME NULL)",
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            "CREATE TABLE IF NOT EXISTS repair_part_requests (ticket_id VARCHAR(40) NOT NULL, sku VARCHAR(60) NOT NULL, quantity INT NOT NULL, PRIMARY KEY(ticket_id,sku))",
            "CREATE TABLE IF NOT EXISTS repair_parts_used (id VARCHAR(40) PRIMARY KEY, ticket_id VARCHAR(40) NOT NULL, sku VARCHAR(60) NOT NULL, quantity INT NOT NULL, unit_cost DECIMAL(12,2) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS suppliers (supplier_id VARCHAR(40) PRIMARY KEY, name VARCHAR(160) NOT NULL, contact_email VARCHAR(254) NOT NULL, phone VARCHAR(60) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS stock_movements (movement_id VARCHAR(40) PRIMARY KEY, sku VARCHAR(60) NOT NULL, movement_type VARCHAR(50) NOT NULL, quantity INT NOT NULL, unit_cost DECIMAL(12,2) NOT NULL, reference_id VARCHAR(80) NOT NULL, recorded_by VARCHAR(160) NOT NULL, recorded_at DATETIME NOT NULL)"
        ];
        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        foreach (string sql in schema)
        {
            await using MySqlCommand command = new(sql, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        await EnsureColumnAsync(connection, "parts", "retail_price", "DECIMAL(12,2) NOT NULL DEFAULT 0");
        await EnsureColumnAsync(connection, "parts", "reorder_threshold", "INT NOT NULL DEFAULT 2");
        await EnsureColumnAsync(connection, "parts", "key_specs", "TEXT NULL");
        await EnsureColumnAsync(connection, "parts", "serial_numbers", "TEXT NULL");
        await EnsureColumnAsync(connection, "sale_items", "unit_cost", "DECIMAL(12,2) NOT NULL DEFAULT 0");
        await EnsureColumnAsync(connection, "repair_tickets", "quote_approval_by", "VARCHAR(160) NOT NULL DEFAULT ''");
        await EnsureColumnAsync(connection, "repair_tickets", "quote_approval_channel", "VARCHAR(40) NOT NULL DEFAULT ''");
        await EnsureColumnAsync(connection, "repair_tickets", "quote_approval_note", "TEXT NULL");
        await EnsureColumnAsync(connection, "repair_tickets", "quote_approval_at", "DATETIME NULL");
        await EnsureColumnAsync(connection, "repair_tickets", "amount_paid", "DECIMAL(12,2) NOT NULL DEFAULT 0");
        await EnsureColumnAsync(connection, "repair_tickets", "payment_method", "VARCHAR(40) NOT NULL DEFAULT ''");
        await EnsureColumnAsync(connection, "repair_tickets", "paid_at", "DATETIME NULL");
        await EnsureColumnAsync(connection, "repair_tickets", "invoice_number", "VARCHAR(40) NOT NULL DEFAULT ''");
        await EnsureColumnAsync(connection, "repair_tickets", "service_warranty_expires", "DATE NULL");
        await EnsureColumnAsync(connection, "repair_tickets", "completed_at", "DATETIME NULL");
<<<<<<< HEAD
        await EnsureColumnAsync(connection, "repair_tickets", "due_date", "DATE NULL");
        await EnsureColumnAsync(connection, "repair_tickets", "work_notes", "TEXT NULL");
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }

    /// <summary>Loads saved records and returns false when this database has no app records yet.</summary>
    public static async Task<bool> LoadAsync(CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using (MySqlCommand count = new("SELECT COUNT(*) FROM users", connection))
            if (Convert.ToInt32(await count.ExecuteScalarAsync(cancellationToken)) == 0) return false;

        CheckFixStore.Users.Clear(); CheckFixStore.Borrowers.Clear(); CheckFixStore.Parts.Clear();
        CheckFixStore.Reservations.Clear(); CheckFixStore.Checkouts.Clear(); CheckFixStore.Payments.Clear(); CheckFixStore.InventoryEvents.Clear(); CheckFixStore.Reminders.Clear(); CheckFixStore.WorkOrders.Clear();
        ShopStore.Customers.Clear(); ShopStore.Devices.Clear(); ShopStore.Sales.Clear(); ShopStore.Buybacks.Clear(); ShopStore.Repairs.Clear(); ShopStore.Suppliers.Clear(); ShopStore.StockMovements.Clear();
        await ReadAsync(connection, "SELECT user_id,username,display_name,role,department,borrower_id,is_active,password_salt,password_hash FROM users", r =>
<<<<<<< HEAD
            CheckFixStore.Users.Add(UserAccount.Restore(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),B(r,6),Convert.FromBase64String(S(r,7)),Convert.FromBase64String(S(r,8)))));
=======
            CheckFixStore.Users.Add(new UserAccount(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),B(r,6),Convert.FromBase64String(S(r,7)),Convert.FromBase64String(S(r,8)))));
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        foreach (UserAccount account in CheckFixStore.Users.Where(user => user.Role == "Borrower").ToList()) CheckFixStore.Users.Remove(account);
        await ReadAsync(connection, "SELECT borrower_id,full_name,department,email,phone,borrowing_limit,is_active,suspension_reason,has_unresolved_damage FROM borrowers", r =>
        {
            Borrower b = new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),I(r,5));
            if (!B(r,6)) b.Suspend(string.IsNullOrWhiteSpace(S(r,7)) ? "Suspended" : S(r,7));
            CheckFixStore.Borrowers.Add(b);
            if (B(r,8)) b.SetUnresolvedDamage(true);
        });
        await ReadAsync(connection, "SELECT asset_tag,name,description,category,brand,model,serial_number,purchase_date,cost,warranty_expiry,location,item_condition,status,quantity,photo_path,adjustment_reason,retail_price,reorder_threshold,key_specs,serial_numbers FROM parts", r =>
        {
            EquipmentItem p = new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),S(r,6),D(r,7),M(r,8),S(r,9),S(r,10),S(r,11),S(r,12),I(r,13),S(r,14));
            p.LastAdjustmentReason = S(r,15); p.RetailPrice=M(r,16); if(p.RetailPrice<=0&&p.Cost>0)p.RetailPrice=decimal.Round(p.Cost*1.18m,2); p.ReorderThreshold=I(r,17); p.KeySpecs=S(r,18); if(!string.IsNullOrWhiteSpace(S(r,19)))p.SerialNumber=S(r,19); CheckFixStore.Parts.Add(p); CheckFixStore.AddCategory(p.Category); CheckFixStore.AddLocation(p.Location);
        });
<<<<<<< HEAD
=======
        CheckFixStore.AddExpandedProducts();
        CheckFixStore.EnsureProductImagePaths();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        await ReadAsync(connection, "SELECT request_id,asset_tag,borrower_id,pickup_date,return_date,status,quantity FROM reservations", r =>
            CheckFixStore.Reservations.Add(new(S(r,0),S(r,1),S(r,2),D(r,3),D(r,4),S(r,5),I(r,6))));
        await ReadAsync(connection, "SELECT checkout_id,asset_tag,borrower_id,checkout_date,due_date,issuing_staff,checkout_condition,reservation_id,quantity,status,return_date,return_condition,accessories,issue_notes,return_photo_path,issue_resolution,penalty FROM checkouts", r =>
        {
            LoanRecord loan = new(S(r,0),S(r,1),S(r,2),D(r,3),D(r,4),S(r,5),S(r,6))
            { ReservationId=S(r,7), Quantity=I(r,8), Status=S(r,9), ReturnDate=ND(r,10), ReturnCondition=S(r,11), Accessories=S(r,12), IssueNotes=S(r,13), ReturnPhotoPath=S(r,14), IssueResolution=S(r,15), Penalty=M(r,16) };
            CheckFixStore.Checkouts.Add(loan);
        });
        await ReadAsync(connection, "SELECT payment_id,checkout_id,amount,payment_method,received_by,payment_date,note FROM payments", r =>
            CheckFixStore.Payments.Add(new PaymentRecord(S(r,0),S(r,1),M(r,2),S(r,3),S(r,4),Convert.ToDateTime(r.GetValue(5)),S(r,6))));
        await ReadAsync(connection, "SELECT event_id,asset_tag,event_type,quantity_delta,from_location,to_location,reason,recorded_by,recorded_at FROM inventory_events", r =>
            CheckFixStore.InventoryEvents.Add(new InventoryEvent(S(r,0),S(r,1),S(r,2),I(r,3),S(r,4),S(r,5),S(r,6),S(r,7),Convert.ToDateTime(r.GetValue(8)))));
        await ReadAsync(connection, "SELECT reminder_id,checkout_id,recorded_at,recorded_by,method,details FROM reminders", r =>
            CheckFixStore.Reminders.Add(new ReminderRecord(S(r,0),S(r,1),Convert.ToDateTime(r.GetValue(2)),S(r,3),S(r,4),S(r,5))));
        await ReadAsync(connection, "SELECT work_order_id,asset_tag,issue,assigned_to,reported_on,scheduled_date,completed_date,status,cost,work_performed FROM work_orders", r =>
        {
            WorkOrder work = new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,7)) { ReportedOn=D(r,4), ScheduledDate=ND(r,5), CompletedDate=ND(r,6), Cost=M(r,8), WorkPerformed=S(r,9) };
            CheckFixStore.WorkOrders.Add(work);
        });
        await ReadAsync(connection,"SELECT customer_id,name,email,phone,store_credit FROM customers",r=>ShopStore.Customers.Add(new(S(r,0),S(r,1),S(r,2),S(r,3)){StoreCredit=M(r,4)}));
        await ReadAsync(connection,"SELECT device_id,customer_id,device_type,make,model,serial_number,specs FROM customer_devices",r=>ShopStore.Devices.Add(new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),S(r,6))));
        await ReadAsync(connection,"SELECT sale_id,customer_id,cashier,payment_method,subtotal,discount,tax,sold_at FROM retail_sales",r=>ShopStore.Sales.Add(new(S(r,0),S(r,1),S(r,2),S(r,3),M(r,4),M(r,5),M(r,6),Convert.ToDateTime(r.GetValue(7)))));
        await ReadAsync(connection,"SELECT sale_item_id,sale_id,sku,serial_number,quantity,unit_price,warranty_expires,unit_cost FROM sale_items",r=>{var sale=ShopStore.Sales.FirstOrDefault(x=>x.SaleId==S(r,1));if(sale!=null)sale.Items.Add(new SaleItem(S(r,0),S(r,1),S(r,2),S(r,3),I(r,4),M(r,5),S(r,6)){UnitCost=M(r,7)});});
        await ReadAsync(connection,"SELECT buyback_id,customer_id,staff,total_value,payout_type,bought_at FROM buybacks",r=>ShopStore.Buybacks.Add(new(S(r,0),S(r,1),S(r,2),M(r,3),S(r,4),Convert.ToDateTime(r.GetValue(5)))));
        await ReadAsync(connection,"SELECT item_id,buyback_id,name,category,serial_number,item_condition,value,tested FROM buyback_items",r=>{var b=ShopStore.Buybacks.FirstOrDefault(x=>x.BuybackId==S(r,1));b?.Items.Add(new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),M(r,6),B(r,7)));});
<<<<<<< HEAD
        await ReadAsync(connection,"SELECT ticket_id,customer_id,device_id,symptoms,intake_condition,accessories,diagnostic_fee,technician,status,approval_status,findings,labor_hours,labor_rate,approved_estimate,parts_allocated,payment_complete,created_at,test_checklist,quote_approval_by,quote_approval_channel,quote_approval_note,quote_approval_at,amount_paid,payment_method,paid_at,invoice_number,service_warranty_expires,completed_at,due_date,work_notes FROM repair_tickets",r=>{var t=new RepairTicket(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),M(r,6),S(r,7)){Status=S(r,8),ApprovalStatus=S(r,9),Findings=S(r,10),LaborHours=M(r,11),LaborRate=M(r,12),ApprovedEstimate=M(r,13),PartsAllocated=B(r,14),PaymentComplete=B(r,15),CreatedAt=Convert.ToDateTime(r.GetValue(16)),QuoteApprovalBy=S(r,18),QuoteApprovalChannel=S(r,19),QuoteApprovalNote=S(r,20),QuoteApprovalAt=ND(r,21),AmountPaid=M(r,22),PaymentMethod=S(r,23),PaidAt=ND(r,24),InvoiceNumber=S(r,25),ServiceWarrantyExpires=S(r,26),CompletedAt=ND(r,27),DueDate=ND(r,28),WorkNotes=S(r,29)};foreach(string item in S(r,17).Split('\n',StringSplitOptions.RemoveEmptyEntries))t.TestChecklist.Add(item);ShopStore.Repairs.Add(t);});
=======
        await ReadAsync(connection,"SELECT ticket_id,customer_id,device_id,symptoms,intake_condition,accessories,diagnostic_fee,technician,status,approval_status,findings,labor_hours,labor_rate,approved_estimate,parts_allocated,payment_complete,created_at,test_checklist,quote_approval_by,quote_approval_channel,quote_approval_note,quote_approval_at,amount_paid,payment_method,paid_at,invoice_number,service_warranty_expires,completed_at FROM repair_tickets",r=>{var t=new RepairTicket(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),M(r,6),S(r,7)){Status=S(r,8),ApprovalStatus=S(r,9),Findings=S(r,10),LaborHours=M(r,11),LaborRate=M(r,12),ApprovedEstimate=M(r,13),PartsAllocated=B(r,14),PaymentComplete=B(r,15),CreatedAt=Convert.ToDateTime(r.GetValue(16)),QuoteApprovalBy=S(r,18),QuoteApprovalChannel=S(r,19),QuoteApprovalNote=S(r,20),QuoteApprovalAt=ND(r,21),AmountPaid=M(r,22),PaymentMethod=S(r,23),PaidAt=ND(r,24),InvoiceNumber=S(r,25),ServiceWarrantyExpires=S(r,26),CompletedAt=ND(r,27)};foreach(string item in S(r,17).Split('\n',StringSplitOptions.RemoveEmptyEntries))t.TestChecklist.Add(item);ShopStore.Repairs.Add(t);});
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        await ReadAsync(connection,"SELECT ticket_id,sku,quantity FROM repair_part_requests",r=>{var t=ShopStore.Repairs.FirstOrDefault(x=>x.TicketId==S(r,0));t?.RequestedParts.Add(new(S(r,0),S(r,1),I(r,2)));});
        await ReadAsync(connection,"SELECT id,ticket_id,sku,quantity,unit_cost FROM repair_parts_used",r=>{var t=ShopStore.Repairs.FirstOrDefault(x=>x.TicketId==S(r,1));t?.PartsUsed.Add(new(S(r,0),S(r,1),S(r,2),I(r,3),M(r,4)));});
        await ReadAsync(connection,"SELECT supplier_id,name,contact_email,phone FROM suppliers",r=>ShopStore.Suppliers.Add(new(S(r,0),S(r,1),S(r,2),S(r,3))));
        await ReadAsync(connection,"SELECT movement_id,sku,movement_type,quantity,unit_cost,reference_id,recorded_by,recorded_at FROM stock_movements",r=>ShopStore.StockMovements.Add(new(S(r,0),S(r,1),S(r,2),I(r,3),M(r,4),S(r,5),S(r,6),Convert.ToDateTime(r.GetValue(7)))));
<<<<<<< HEAD
=======
        if(ShopStore.Customers.Count==0) foreach(Borrower b in CheckFixStore.Borrowers) ShopStore.Customers.Add(new("CUS-"+b.BorrowerId,b.FullName,b.Email,b.Phone));
        if(ShopStore.Suppliers.Count==0) ShopStore.Suppliers.Add(new("SUP-001","Demo Components Wholesale","sales@example.org","555-0201"));
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        await using (MySqlCommand settings = new("SELECT setting_key,setting_value FROM app_settings", connection))
        await using (MySqlDataReader reader = await settings.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
            {
                string key = reader.GetString(0), value = reader.GetString(1);
                if (key == "maximum_checkout_days" && int.TryParse(value, out int days)) CheckFixStore.MaximumCheckoutDays = days;
                else if (key == "default_borrowing_limit" && int.TryParse(value, out int limit)) CheckFixStore.DefaultBorrowingLimit = limit;
                else if (key == "daily_overdue_penalty" && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal fee)) CheckFixStore.DailyOverduePenalty = fee;
                else if (key == "sales_tax_rate" && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal tax)) ShopStore.TaxRate = tax;
                else if (key == "default_markup_rate" && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal markup)) ShopStore.DefaultMarkupRate = markup;
                else if (key == "low_stock_threshold" && int.TryParse(value, out int reorder)) ShopStore.LowStockThreshold = reorder;
                else if (key == "default_labor_rate" && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal labor)) ShopStore.DefaultLaborRate = labor;
                else if (key == "service_warranty_months" && int.TryParse(value, out int warrantyMonths)) ShopStore.ServiceWarrantyMonths = Math.Clamp(warrantyMonths,0,60);
            }
        foreach (Borrower borrower in CheckFixStore.Borrowers) CheckFixStore.RefreshBorrowerStanding(borrower);
        foreach (EquipmentItem item in CheckFixStore.Parts) CheckFixStore.RecalculatePartStatus(item.AssetTag);
<<<<<<< HEAD
=======
        CheckFixStore.MarkLoadedFromDatabase();
        ShopStore.MarkLoadedFromDatabase();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        return true;
    }

    /// <summary>Saves the current app snapshot atomically. Intended for a single desktop writer.</summary>
    public static async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            foreach (string table in new[] { "repair_parts_used", "repair_part_requests", "sale_items", "buyback_items", "repair_tickets", "retail_sales", "buybacks", "customer_devices", "customers", "suppliers", "stock_movements", "reminders", "inventory_events", "payments", "checkouts", "reservations", "work_orders", "parts", "borrowers", "users", "app_settings" })
                await ExecuteAsync(connection, transaction, "DELETE FROM " + table, cancellationToken);
            foreach (UserAccount u in CheckFixStore.Users)
                await ExecuteAsync(connection,transaction,"INSERT INTO users VALUES (@id,@username,@name,@role,@department,@borrower,@active,@salt,@hash)",cancellationToken,
                    ("@id",u.UserId),("@username",u.Username),("@name",u.DisplayName),("@role",u.Role),("@department",u.Department),("@borrower",u.BorrowerId),("@active",u.IsActive),("@salt",u.PasswordSaltBase64),("@hash",u.PasswordHashBase64));
            foreach (Borrower b in CheckFixStore.Borrowers)
                await ExecuteAsync(connection,transaction,"INSERT INTO borrowers VALUES (@id,@name,@department,@email,@phone,@limit,@active,@reason,@damage)",cancellationToken,
                    ("@id",b.BorrowerId),("@name",b.FullName),("@department",b.DepartmentOrClass),("@email",b.Email),("@phone",b.Phone),("@limit",b.BorrowingLimit),("@active",b.IsActive),("@reason",b.SuspensionReason),("@damage",b.HasUnresolvedDamage));
            foreach (EquipmentItem p in CheckFixStore.Parts)
                await ExecuteAsync(connection,transaction,"INSERT INTO parts (asset_tag,name,description,category,brand,model,serial_number,purchase_date,cost,warranty_expiry,location,item_condition,status,quantity,photo_path,adjustment_reason,retail_price,reorder_threshold,key_specs,serial_numbers) VALUES (@tag,@name,@description,@category,@brand,@model,@serial,@purchase,@cost,@warranty,@location,@condition,@status,@qty,@photo,@reason,@retail,@reorder,@specs,@serials)",cancellationToken,
                    ("@tag",p.AssetTag),("@name",p.Name),("@description",p.Description),("@category",p.Category),("@brand",p.Brand),("@model",p.Model),("@serial",p.SerialNumber.Split(new[]{'\r','\n',',',';'},StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).FirstOrDefault()??""),("@serials",p.SerialNumber),("@purchase",p.PurchaseDate.Date),("@cost",p.Cost),("@warranty",p.WarrantyExpiry),("@location",p.Location),("@condition",p.Condition),("@status",p.Status),("@qty",p.Quantity),("@photo",p.PhotoPath),("@reason",p.LastAdjustmentReason),("@retail",p.RetailPrice),("@reorder",p.ReorderThreshold),("@specs",p.KeySpecs));
            foreach (ReservationRecord r in CheckFixStore.Reservations)
                await ExecuteAsync(connection,transaction,"INSERT INTO reservations VALUES (@id,@tag,@borrower,@pickup,@return,@status,@qty)",cancellationToken,
                    ("@id",r.RequestId),("@tag",r.AssetTag),("@borrower",r.BorrowerId),("@pickup",r.PickupDate),("@return",r.ReturnDate),("@status",r.Status),("@qty",r.Quantity));
            foreach (LoanRecord l in CheckFixStore.Checkouts)
                await ExecuteAsync(connection,transaction,"INSERT INTO checkouts VALUES (@id,@tag,@borrower,@checkout,@due,@staff,@condition,@reservation,@qty,@status,@returnDate,@returnCondition,@accessories,@notes,@photo,@resolution,@penalty)",cancellationToken,
                    ("@id",l.CheckoutId),("@tag",l.AssetTag),("@borrower",l.BorrowerId),("@checkout",l.CheckoutDate),("@due",l.DueDate),("@staff",l.IssuingStaff),("@condition",l.CheckoutCondition),("@reservation",l.ReservationId),("@qty",l.Quantity),("@status",l.Status),("@returnDate",Db(l.ReturnDate)),("@returnCondition",l.ReturnCondition),("@accessories",l.Accessories),("@notes",l.IssueNotes),("@photo",l.ReturnPhotoPath),("@resolution",l.IssueResolution),("@penalty",l.Penalty));
            foreach (PaymentRecord payment in CheckFixStore.Payments)
                await ExecuteAsync(connection,transaction,"INSERT INTO payments VALUES (@id,@checkout,@amount,@method,@receivedBy,@date,@note)",cancellationToken,
                    ("@id",payment.PaymentId),("@checkout",payment.CheckoutId),("@amount",payment.Amount),("@method",payment.Method),("@receivedBy",payment.ReceivedBy),("@date",payment.PaymentDate),("@note",payment.Note));
            foreach (InventoryEvent item in CheckFixStore.InventoryEvents)
                await ExecuteAsync(connection,transaction,"INSERT INTO inventory_events VALUES (@id,@tag,@type,@delta,@from,@to,@reason,@by,@at)",cancellationToken,
                    ("@id",item.EventId),("@tag",item.AssetTag),("@type",item.EventType),("@delta",item.QuantityDelta),("@from",item.FromLocation),("@to",item.ToLocation),("@reason",item.Reason),("@by",item.RecordedBy),("@at",item.RecordedAt));
            foreach (ReminderRecord reminder in CheckFixStore.Reminders)
                await ExecuteAsync(connection,transaction,"INSERT INTO reminders VALUES (@id,@checkout,@at,@by,@method,@details)",cancellationToken,
                    ("@id",reminder.ReminderId),("@checkout",reminder.CheckoutId),("@at",reminder.RecordedAt),("@by",reminder.RecordedBy),("@method",reminder.Method),("@details",reminder.Details));
            foreach (WorkOrder w in CheckFixStore.WorkOrders)
                await ExecuteAsync(connection,transaction,"INSERT INTO work_orders VALUES (@id,@tag,@issue,@assigned,@reported,@scheduled,@completed,@status,@cost,@work)",cancellationToken,
                    ("@id",w.WorkOrderId),("@tag",w.AssetTag),("@issue",w.Issue),("@assigned",w.AssignedTo),("@reported",w.ReportedOn),("@scheduled",Db(w.ScheduledDate)),("@completed",Db(w.CompletedDate)),("@status",w.Status),("@cost",w.Cost),("@work",w.WorkPerformed));
            foreach(var c in ShopStore.Customers) await ExecuteAsync(connection,transaction,"INSERT INTO customers VALUES (@id,@name,@email,@phone,@credit)",cancellationToken,("@id",c.CustomerId),("@name",c.Name),("@email",c.Email),("@phone",c.Phone),("@credit",c.StoreCredit));
            foreach(var d in ShopStore.Devices) await ExecuteAsync(connection,transaction,"INSERT INTO customer_devices VALUES (@id,@customer,@type,@make,@model,@serial,@specs)",cancellationToken,("@id",d.DeviceId),("@customer",d.CustomerId),("@type",d.DeviceType),("@make",d.Make),("@model",d.Model),("@serial",d.SerialNumber),("@specs",d.Specs));
            foreach(var s in ShopStore.Sales){await ExecuteAsync(connection,transaction,"INSERT INTO retail_sales VALUES (@id,@customer,@cashier,@method,@subtotal,@discount,@tax,@at)",cancellationToken,("@id",s.SaleId),("@customer",s.CustomerId),("@cashier",s.Cashier),("@method",s.PaymentMethod),("@subtotal",s.Subtotal),("@discount",s.Discount),("@tax",s.Tax),("@at",s.SoldAt));foreach(var i in s.Items)await ExecuteAsync(connection,transaction,"INSERT INTO sale_items (sale_item_id,sale_id,sku,serial_number,quantity,unit_price,warranty_expires,unit_cost) VALUES (@id,@sale,@sku,@serial,@qty,@price,@warranty,@cost)",cancellationToken,("@id",i.SaleItemId),("@sale",i.SaleId),("@sku",i.Sku),("@serial",i.SerialNumber),("@qty",i.Quantity),("@price",i.UnitPrice),("@warranty",i.WarrantyExpires),("@cost",i.UnitCost));}
            foreach(var b in ShopStore.Buybacks){await ExecuteAsync(connection,transaction,"INSERT INTO buybacks VALUES (@id,@customer,@staff,@value,@type,@at)",cancellationToken,("@id",b.BuybackId),("@customer",b.CustomerId),("@staff",b.Staff),("@value",b.TotalValue),("@type",b.PayoutType),("@at",b.BoughtAt));foreach(var i in b.Items)await ExecuteAsync(connection,transaction,"INSERT INTO buyback_items VALUES (@id,@buyback,@name,@category,@serial,@condition,@value,@tested)",cancellationToken,("@id",i.ItemId),("@buyback",i.BuybackId),("@name",i.Name),("@category",i.Category),("@serial",i.SerialNumber),("@condition",i.Condition),("@value",i.Value),("@tested",i.Tested));}
<<<<<<< HEAD
            foreach (var t in ShopStore.Repairs)
            {
                await ExecuteAsync(connection, transaction,
                    "INSERT INTO repair_tickets (ticket_id,customer_id,device_id,symptoms,intake_condition,accessories,diagnostic_fee,technician,status,approval_status,findings,labor_hours,labor_rate,approved_estimate,parts_allocated,payment_complete,created_at,test_checklist,quote_approval_by,quote_approval_channel,quote_approval_note,quote_approval_at,amount_paid,payment_method,paid_at,invoice_number,service_warranty_expires,completed_at,due_date,work_notes) VALUES (@id,@customer,@device,@symptoms,@condition,@accessories,@fee,@tech,@status,@approval,@findings,@hours,@rate,@estimate,@allocated,@paid,@created,@checklist,@approvalBy,@approvalChannel,@approvalNote,@approvalAt,@amountPaid,@paymentMethod,@paidAt,@invoice,@warranty,@completedAt,@dueDate,@workNotes)",
                    cancellationToken,
                    ("@id", t.TicketId), ("@customer", t.CustomerId), ("@device", t.DeviceId), ("@symptoms", t.Symptoms),
                    ("@condition", t.IntakeCondition), ("@accessories", t.Accessories), ("@fee", t.DiagnosticFee), ("@tech", t.Technician),
                    ("@status", t.Status), ("@approval", t.ApprovalStatus), ("@findings", t.Findings), ("@hours", t.LaborHours),
                    ("@rate", t.LaborRate), ("@estimate", t.ApprovedEstimate), ("@allocated", t.PartsAllocated), ("@paid", t.PaymentComplete),
                    ("@created", t.CreatedAt), ("@checklist", string.Join("\n", t.TestChecklist)), ("@approvalBy", t.QuoteApprovalBy),
                    ("@approvalChannel", t.QuoteApprovalChannel), ("@approvalNote", t.QuoteApprovalNote), ("@approvalAt", t.QuoteApprovalAt),
                    ("@amountPaid", t.AmountPaid), ("@paymentMethod", t.PaymentMethod), ("@paidAt", t.PaidAt), ("@invoice", t.InvoiceNumber),
                    ("@warranty", DateTime.TryParse(t.ServiceWarrantyExpires, out DateTime warranty) ? warranty.Date : DBNull.Value),
                    ("@completedAt", t.CompletedAt), ("@dueDate", Db(t.DueDate)), ("@workNotes", t.WorkNotes));
                foreach (var i in t.RequestedParts)
                    await ExecuteAsync(connection, transaction, "INSERT INTO repair_part_requests VALUES (@ticket,@sku,@qty)", cancellationToken,
                        ("@ticket", i.TicketId), ("@sku", i.Sku), ("@qty", i.Quantity));
                foreach (var i in t.PartsUsed)
                    await ExecuteAsync(connection, transaction, "INSERT INTO repair_parts_used VALUES (@id,@ticket,@sku,@qty,@cost)", cancellationToken,
                        ("@id", i.Id), ("@ticket", i.TicketId), ("@sku", i.Sku), ("@qty", i.Quantity), ("@cost", i.UnitCost));
            }
=======
            foreach(var t in ShopStore.Repairs){await ExecuteAsync(connection,transaction,"INSERT INTO repair_tickets (ticket_id,customer_id,device_id,symptoms,intake_condition,accessories,diagnostic_fee,technician,status,approval_status,findings,labor_hours,labor_rate,approved_estimate,parts_allocated,payment_complete,created_at,test_checklist,quote_approval_by,quote_approval_channel,quote_approval_note,quote_approval_at,amount_paid,payment_method,paid_at,invoice_number,service_warranty_expires,completed_at) VALUES (@id,@customer,@device,@symptoms,@condition,@accessories,@fee,@tech,@status,@approval,@findings,@hours,@rate,@estimate,@allocated,@paid,@created,@checklist,@approvalBy,@approvalChannel,@approvalNote,@approvalAt,@amountPaid,@paymentMethod,@paidAt,@invoice,@warranty,@completedAt)",cancellationToken,("@id",t.TicketId),("@customer",t.CustomerId),("@device",t.DeviceId),("@symptoms",t.Symptoms),("@condition",t.IntakeCondition),("@accessories",t.Accessories),("@fee",t.DiagnosticFee),("@tech",t.Technician),("@status",t.Status),("@approval",t.ApprovalStatus),("@findings",t.Findings),("@hours",t.LaborHours),("@rate",t.LaborRate),("@estimate",t.ApprovedEstimate),("@allocated",t.PartsAllocated),("@paid",t.PaymentComplete),("@created",t.CreatedAt),("@checklist",string.Join("\n",t.TestChecklist)),("@approvalBy",t.QuoteApprovalBy),("@approvalChannel",t.QuoteApprovalChannel),("@approvalNote",t.QuoteApprovalNote),("@approvalAt",t.QuoteApprovalAt),("@amountPaid",t.AmountPaid),("@paymentMethod",t.PaymentMethod),("@paidAt",t.PaidAt),("@invoice",t.InvoiceNumber),("@warranty",DateTime.TryParse(t.ServiceWarrantyExpires,out DateTime warranty)?warranty.Date:DBNull.Value),("@completedAt",t.CompletedAt));foreach(var i in t.RequestedParts)await ExecuteAsync(connection,transaction,"INSERT INTO repair_part_requests VALUES (@ticket,@sku,@qty)",cancellationToken,("@ticket",i.TicketId),("@sku",i.Sku),("@qty",i.Quantity));foreach(var i in t.PartsUsed)await ExecuteAsync(connection,transaction,"INSERT INTO repair_parts_used VALUES (@id,@ticket,@sku,@qty,@cost)",cancellationToken,("@id",i.Id),("@ticket",i.TicketId),("@sku",i.Sku),("@qty",i.Quantity),("@cost",i.UnitCost));}
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            foreach(var s in ShopStore.Suppliers) await ExecuteAsync(connection,transaction,"INSERT INTO suppliers VALUES (@id,@name,@email,@phone)",cancellationToken,("@id",s.SupplierId),("@name",s.Name),("@email",s.ContactEmail),("@phone",s.Phone));
            foreach(var m in ShopStore.StockMovements) await ExecuteAsync(connection,transaction,"INSERT INTO stock_movements VALUES (@id,@sku,@type,@qty,@cost,@ref,@by,@at)",cancellationToken,("@id",m.MovementId),("@sku",m.Sku),("@type",m.Type),("@qty",m.Quantity),("@cost",m.UnitCost),("@ref",m.Reference),("@by",m.RecordedBy),("@at",m.RecordedAt));
            await ExecuteAsync(connection,transaction,"INSERT INTO app_settings VALUES ('maximum_checkout_days',@days),('default_borrowing_limit',@limit),('daily_overdue_penalty',@fee),('sales_tax_rate',@tax),('default_markup_rate',@markup),('low_stock_threshold',@reorder),('default_labor_rate',@labor),('service_warranty_months',@warranty)",cancellationToken,
                ("@days",CheckFixStore.MaximumCheckoutDays),("@limit",CheckFixStore.DefaultBorrowingLimit),("@fee",CheckFixStore.DailyOverduePenalty.ToString(System.Globalization.CultureInfo.InvariantCulture)),("@tax",ShopStore.TaxRate.ToString(System.Globalization.CultureInfo.InvariantCulture)),("@markup",ShopStore.DefaultMarkupRate.ToString(System.Globalization.CultureInfo.InvariantCulture)),("@reorder",ShopStore.LowStockThreshold),("@labor",ShopStore.DefaultLaborRate.ToString(System.Globalization.CultureInfo.InvariantCulture)),("@warranty",ShopStore.ServiceWarrantyMonths));
            await transaction.CommitAsync(cancellationToken);
        }
        catch { await transaction.RollbackAsync(cancellationToken); throw; }
    }

    private static async Task ReadAsync(MySqlConnection connection,string sql,Action<MySqlDataReader> map,CancellationToken ct = default)
    {
        await using MySqlCommand command = new(sql,connection);
        await using MySqlDataReader reader = await command.ExecuteReaderAsync(ct);
        while(await reader.ReadAsync(ct)) map(reader);
    }
    private static async Task EnsureColumnAsync(MySqlConnection connection,string table,string column,string definition,CancellationToken ct=default)
    {
        await using MySqlCommand check=new("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table AND COLUMN_NAME=@column",connection);
        check.Parameters.AddWithValue("@table",table);check.Parameters.AddWithValue("@column",column);
        if(Convert.ToInt32(await check.ExecuteScalarAsync(ct))==0)
        {
            await using MySqlCommand alter=new($"ALTER TABLE `{table}` ADD COLUMN `{column}` {definition}",connection);
            await alter.ExecuteNonQueryAsync(ct);
        }
    }
    private static async Task ExecuteAsync(MySqlConnection c,MySqlTransaction t,string sql,CancellationToken ct,params (string Name,object? Value)[] args)
    {
        await using MySqlCommand command = new(sql,c,t);
        foreach(var (name,value) in args) command.Parameters.AddWithValue(name,value ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(ct);
    }
    private static object Db(DateTime? value) => value.HasValue ? value.Value.Date : DBNull.Value;
    private static string S(MySqlDataReader r,int i) => r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i),System.Globalization.CultureInfo.InvariantCulture) ?? "";
    private static int I(MySqlDataReader r,int i) => Convert.ToInt32(r.GetValue(i),System.Globalization.CultureInfo.InvariantCulture);
    private static bool B(MySqlDataReader r,int i) => Convert.ToBoolean(r.GetValue(i),System.Globalization.CultureInfo.InvariantCulture);
    private static decimal M(MySqlDataReader r,int i) => Convert.ToDecimal(r.GetValue(i),System.Globalization.CultureInfo.InvariantCulture);
    private static DateTime D(MySqlDataReader r,int i) => Convert.ToDateTime(r.GetValue(i),System.Globalization.CultureInfo.InvariantCulture);
    private static DateTime? ND(MySqlDataReader r,int i) => r.IsDBNull(i) ? null : D(r,i);
}

