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

    public static async Task InitializeSchemaAsync(CancellationToken cancellationToken = default)
    {
        string[] schema =
        [
            "CREATE TABLE IF NOT EXISTS app_settings (setting_key VARCHAR(80) PRIMARY KEY, setting_value VARCHAR(255) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS users (user_id VARCHAR(40) PRIMARY KEY, username VARCHAR(100) NOT NULL UNIQUE, display_name VARCHAR(160) NOT NULL, role VARCHAR(80) NOT NULL, department VARCHAR(160) NOT NULL, borrower_id VARCHAR(40) NOT NULL, is_active BOOLEAN NOT NULL, password_salt VARCHAR(100) NOT NULL, password_hash VARCHAR(150) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS borrowers (borrower_id VARCHAR(40) PRIMARY KEY, full_name VARCHAR(160) NOT NULL, department VARCHAR(160) NOT NULL, email VARCHAR(254) NOT NULL, phone VARCHAR(60) NOT NULL, borrowing_limit INT NOT NULL, is_active BOOLEAN NOT NULL, suspension_reason VARCHAR(500) NOT NULL, has_unresolved_damage BOOLEAN NOT NULL)",
            "CREATE TABLE IF NOT EXISTS parts (asset_tag VARCHAR(60) PRIMARY KEY, name VARCHAR(200) NOT NULL, description TEXT NOT NULL, category VARCHAR(80) NOT NULL, brand VARCHAR(100) NOT NULL, model VARCHAR(120) NOT NULL, serial_number VARCHAR(120) NOT NULL, purchase_date DATE NOT NULL, cost DECIMAL(12,2) NOT NULL, warranty_expiry VARCHAR(80) NOT NULL, location VARCHAR(160) NOT NULL, item_condition VARCHAR(80) NOT NULL, status VARCHAR(40) NOT NULL, quantity INT NOT NULL, photo_path TEXT NOT NULL, adjustment_reason TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS reservations (request_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, borrower_id VARCHAR(40) NOT NULL, pickup_date DATE NOT NULL, return_date DATE NOT NULL, status VARCHAR(40) NOT NULL, quantity INT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS checkouts (checkout_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, borrower_id VARCHAR(40) NOT NULL, checkout_date DATE NOT NULL, due_date DATE NOT NULL, issuing_staff VARCHAR(160) NOT NULL, checkout_condition VARCHAR(100) NOT NULL, reservation_id VARCHAR(40) NOT NULL, quantity INT NOT NULL, status VARCHAR(40) NOT NULL, return_date DATE NULL, return_condition VARCHAR(100) NOT NULL, accessories TEXT NOT NULL, issue_notes TEXT NOT NULL, return_photo_path TEXT NOT NULL, issue_resolution TEXT NOT NULL, penalty DECIMAL(12,2) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS payments (payment_id VARCHAR(40) PRIMARY KEY, checkout_id VARCHAR(40) NOT NULL, amount DECIMAL(12,2) NOT NULL, payment_method VARCHAR(40) NOT NULL, received_by VARCHAR(160) NOT NULL, payment_date DATETIME NOT NULL, note TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS inventory_events (event_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, event_type VARCHAR(40) NOT NULL, quantity_delta INT NOT NULL, from_location VARCHAR(160) NOT NULL, to_location VARCHAR(160) NOT NULL, reason TEXT NOT NULL, recorded_by VARCHAR(160) NOT NULL, recorded_at DATETIME NOT NULL)",
            "CREATE TABLE IF NOT EXISTS reminders (reminder_id VARCHAR(40) PRIMARY KEY, checkout_id VARCHAR(40) NOT NULL, recorded_at DATETIME NOT NULL, recorded_by VARCHAR(160) NOT NULL, method VARCHAR(40) NOT NULL, details TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS work_orders (work_order_id VARCHAR(40) PRIMARY KEY, asset_tag VARCHAR(60) NOT NULL, issue TEXT NOT NULL, assigned_to VARCHAR(160) NOT NULL, reported_on DATE NOT NULL, scheduled_date DATE NULL, completed_date DATE NULL, status VARCHAR(40) NOT NULL, cost DECIMAL(12,2) NOT NULL, work_performed TEXT NOT NULL)"
        ];
        await using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        foreach (string sql in schema)
        {
            await using MySqlCommand command = new(sql, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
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
        await ReadAsync(connection, "SELECT user_id,username,display_name,role,department,borrower_id,is_active,password_salt,password_hash FROM users", r =>
            CheckFixStore.Users.Add(new UserAccount(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),B(r,6),Convert.FromBase64String(S(r,7)),Convert.FromBase64String(S(r,8)))));
        foreach (UserAccount account in CheckFixStore.Users.Where(user => user.Role == "Borrower").ToList()) CheckFixStore.Users.Remove(account);
        await ReadAsync(connection, "SELECT borrower_id,full_name,department,email,phone,borrowing_limit,is_active,suspension_reason,has_unresolved_damage FROM borrowers", r =>
        {
            Borrower b = new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),I(r,5));
            if (!B(r,6)) b.Suspend(string.IsNullOrWhiteSpace(S(r,7)) ? "Suspended" : S(r,7));
            CheckFixStore.Borrowers.Add(b);
            if (B(r,8)) b.SetUnresolvedDamage(true);
        });
        await ReadAsync(connection, "SELECT asset_tag,name,description,category,brand,model,serial_number,purchase_date,cost,warranty_expiry,location,item_condition,status,quantity,photo_path,adjustment_reason FROM parts", r =>
        {
            EquipmentItem p = new(S(r,0),S(r,1),S(r,2),S(r,3),S(r,4),S(r,5),S(r,6),D(r,7),M(r,8),S(r,9),S(r,10),S(r,11),S(r,12),I(r,13),S(r,14));
            p.LastAdjustmentReason = S(r,15); CheckFixStore.Parts.Add(p); CheckFixStore.AddCategory(p.Category); CheckFixStore.AddLocation(p.Location);
        });
        CheckFixStore.AddExpandedProducts();
        CheckFixStore.EnsureProductImagePaths();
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
        await using (MySqlCommand settings = new("SELECT setting_key,setting_value FROM app_settings", connection))
        await using (MySqlDataReader reader = await settings.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
            {
                string key = reader.GetString(0), value = reader.GetString(1);
                if (key == "maximum_checkout_days" && int.TryParse(value, out int days)) CheckFixStore.MaximumCheckoutDays = days;
                else if (key == "default_borrowing_limit" && int.TryParse(value, out int limit)) CheckFixStore.DefaultBorrowingLimit = limit;
                else if (key == "daily_overdue_penalty" && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal fee)) CheckFixStore.DailyOverduePenalty = fee;
            }
        foreach (Borrower borrower in CheckFixStore.Borrowers) CheckFixStore.RefreshBorrowerStanding(borrower);
        foreach (EquipmentItem item in CheckFixStore.Parts) CheckFixStore.RecalculatePartStatus(item.AssetTag);
        CheckFixStore.MarkLoadedFromDatabase();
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
            foreach (string table in new[] { "reminders", "inventory_events", "payments", "checkouts", "reservations", "work_orders", "parts", "borrowers", "users", "app_settings" })
                await ExecuteAsync(connection, transaction, "DELETE FROM " + table, cancellationToken);
            foreach (UserAccount u in CheckFixStore.Users)
                await ExecuteAsync(connection,transaction,"INSERT INTO users VALUES (@id,@username,@name,@role,@department,@borrower,@active,@salt,@hash)",cancellationToken,
                    ("@id",u.UserId),("@username",u.Username),("@name",u.DisplayName),("@role",u.Role),("@department",u.Department),("@borrower",u.BorrowerId),("@active",u.IsActive),("@salt",u.PasswordSaltBase64),("@hash",u.PasswordHashBase64));
            foreach (Borrower b in CheckFixStore.Borrowers)
                await ExecuteAsync(connection,transaction,"INSERT INTO borrowers VALUES (@id,@name,@department,@email,@phone,@limit,@active,@reason,@damage)",cancellationToken,
                    ("@id",b.BorrowerId),("@name",b.FullName),("@department",b.DepartmentOrClass),("@email",b.Email),("@phone",b.Phone),("@limit",b.BorrowingLimit),("@active",b.IsActive),("@reason",b.SuspensionReason),("@damage",b.HasUnresolvedDamage));
            foreach (EquipmentItem p in CheckFixStore.Parts)
                await ExecuteAsync(connection,transaction,"INSERT INTO parts VALUES (@tag,@name,@description,@category,@brand,@model,@serial,@purchase,@cost,@warranty,@location,@condition,@status,@qty,@photo,@reason)",cancellationToken,
                    ("@tag",p.AssetTag),("@name",p.Name),("@description",p.Description),("@category",p.Category),("@brand",p.Brand),("@model",p.Model),("@serial",p.SerialNumber),("@purchase",p.PurchaseDate.Date),("@cost",p.Cost),("@warranty",p.WarrantyExpiry),("@location",p.Location),("@condition",p.Condition),("@status",p.Status),("@qty",p.Quantity),("@photo",p.PhotoPath),("@reason",p.LastAdjustmentReason));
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
            await ExecuteAsync(connection,transaction,"INSERT INTO app_settings VALUES ('maximum_checkout_days',@days),('default_borrowing_limit',@limit),('daily_overdue_penalty',@fee)",cancellationToken,
                ("@days",CheckFixStore.MaximumCheckoutDays),("@limit",CheckFixStore.DefaultBorrowingLimit),("@fee",CheckFixStore.DailyOverduePenalty.ToString(System.Globalization.CultureInfo.InvariantCulture)));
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
