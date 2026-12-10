# CheckFix — 95% project progress, UI 100%

CheckFix is a Windows Forms PC parts inventory and repair workspace. The interface uses a soft neumorphic style and covers CPU, GPU, motherboard, RAM, cooler, SSD, PSU, PC case, fans, and peripherals.

## Open in Visual Studio

Open `CheckFix.slnx`. The project uses the existing `net10.0-windows` target. Main and module screens have Windows Forms designer partial files. Open `Form1.cs [Design]` for the main dashboard, `FeatureFormBase.cs [Design]` for the shared module layout, and any named module `.cs [Design]` file to view its inherited layout. Entry and note dialogs are also designer-backed.

## Forms and implemented workflows

- **Overview:** `Form1` — stock, repair, active checkout and overdue summary; navigation and project progress.
- **User management and borrower registration:** `UserManagementForm` — managers create and manage staff accounts and policies; staff register borrower profiles. Borrowers do not have system logins, and the optional borrower-management module has been removed. Passwords are salted and hashed before storage.
- **PC parts inventory:** `EquipmentInventoryForm` — full component details, optional photo, add/edit, retire, quantity adjustments, transfers, lost/recovered items, and a persistent event history with reasons.
- **Reservations / checkouts:** `ReservationCheckoutForm` — search/filter parts, request dates and quantity, check overlap and limits, approve/decline/cancel, issue with condition and staff, and produce a receipt.
- **Payments / receipts:** `PaymentManagementForm` — record full or partial staff-entered payments against calculated late fees, track payment method and receiver, show remaining balances, and preview/print payment receipts or checkout slips. This records payments; it does not charge a card or connect to a payment provider.
- **Returns / issues:** `ReturnConditionForm` — return condition and accessories, late days and configured fee, optional photo, damage workflow, review and resolution. Staff can log overdue reminder method/details; the app records reminders but does not send them automatically.
- **Repair work orders:** `MaintenanceManagementForm` — report, schedule, start, cancel and complete repairs with work notes and cost; keep affected equipment unavailable until repair is completed.
- **Reports:** `ReportsDashboardForm` — inventory by status, category, and location; date-range activity summaries; maintenance schedule and history; overdue reminders; and filtered CSV export.
- **Designer-backed dialogs:** `PartEntryForm`, `PartIssueForm`, `TeamMemberEntryForm`, `ReservationRequestForm`, and `IssueNoteForm`.

The catalog has 20 seeded PC components and peripherals. The original eight products use locally stored product photos; 12 additional demo products have locally stored illustrative component images. The inventory table displays thumbnails when a photo is supplied; new or edited records may omit the photo. Image source pages and illustration notes are listed in `Assets/ProductImages/SOURCES.md`.

## MySQL storage

The project uses `MySqlConnector` and `MySqlPersistence` for connection checks, schema creation, loading, and transactional saves. Create the database once in MySQL:

```sql
CREATE DATABASE checkfix CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

Set the `CHECKFIX_MYSQL` environment variable to a connection string before launching Visual Studio, for example:

```text
Server=localhost;Port=3306;Database=checkfix;User ID=checkfix_app;Password=YOUR_PASSWORD;
```

The app creates its tables at startup, including `payments`, `inventory_events`, and `reminders`, loads saved records, and saves a transactionally consistent snapshot when module windows close and when the app exits normally. Payment records refer to a checkout and store amount, method, staff receiver, date, and note. Inventory events retain acquisition, transfer, adjustment/write-off, retirement, lost, and recovery actions. Reminder records retain the checkout, date, staff member, method, and details. If MySQL is not configured, it uses demo data in memory. If configured MySQL is unreachable, it warns and continues temporarily in memory. Snapshot saving is intended for one desktop writer at a time; it is not safe for concurrent app instances.

The storage code follows the reference ZIP's separation pattern: `Interface/ICheckFixRepository.cs` defines the storage contract, `DBContext/MySqlCheckFixContext.cs` selects MySQL startup/loading behavior, `Helpers/MySqlHelpers.cs` reads connection settings, and `Services/CheckFixManager.cs` provides app operations with `Services/InMemoryCheckFixRepository.cs` as fallback.

## Progress

- **Overall project: 95% (prototype milestone).** Core desktop workflows are connected through shared records, with role-aware navigation, validation, status transitions, sample data, and optional MySQL persistence. The overview adapts its summary tiles to the available width, reports uncommitted stock and active reservations, shows per-part available units, highlights the active workspace, and explains empty catalog searches.
- **UI/design: 100%.** Forms share a refreshed light palette, the main workspace uses a contrasting navigation rail with active-section highlighting, and the catalog cards surface stock availability and empty search results.
- **Verification:** `dotnet build CheckFix.slnx --no-restore` succeeds with zero warnings and zero errors.
- **Remaining for full delivery:** runtime verification against a provisioned MySQL server, safe multi-instance concurrency, fuller server-side role authorization, automated workflow tests, and final deployment/documentation. If MySQL is not configured, records reset when the app closes; the 95% label describes prototype implementation, not production readiness.

## Build and MySQL verification

The solution builds with `dotnet build CheckFix.slnx --no-restore` (0 warnings, 0 errors). No local MySQL server was available in the development environment, so database connection and round-trip behavior still need to be verified on a machine configured with MySQL and `CHECKFIX_MYSQL`.

## Demo accounts

Use `manager` or `staff` with password `checkfix123`, and choose the matching role at sign-in. Borrower profiles are registered by staff and do not have sign-in accounts. Accounts created in the app persist when MySQL is configured; otherwise they last only for that app session.
