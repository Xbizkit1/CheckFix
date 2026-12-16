# CheckFix PC Parts Retail and Repair

<<<<<<< HEAD
CheckFix is a C# WinForms application for a PC parts retail store and repair shop, based on *Project 8: PC Parts Buy and Repair*. The active workflows cover staff access, customer profiles, point of sale, buybacks, inventory, and customer device repair. Customers are registered and tracked as customers; there is no borrower registration or lending workflow in the active app.
=======
CheckFix is a C# WinForms prototype for a PC parts retail store and repair shop, based on *Project 8: PC Parts Buy and Repair*. It replaces the former checkout/borrowing workflow with point of sale, customer buyback, and customer device repair workflows.

## Demo accounts

All demo accounts use password `checkfix123`:

| Username | Role | Main access |
| --- | --- | --- |
| `manager` | Admin / Shop Manager | Team access, catalog, supplier/restock, policies, reports, sales, buyback, customers, repairs |
| `staff` | Cashier / Sales Staff | POS, buybacks, customer/device registration, repair intake and quote recording |
| `tech` | Technician | Assigned repair tickets, diagnostics, parts requests, job progress and quality checks |
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

## Implemented prototype workflows

- **Catalog and stock:** product/SKU, category, brand/model, key specifications, serial number(s), cost, editable retail price, condition, warranty text, location, stock quantity, reorder threshold, photos, and inventory history.
- **POS:** multi-line cart, per-unit serial capture, available-stock and repair-reservation validation, discount, configured tax, cash/card/digital wallet/store credit, stock deduction, saved unit-cost snapshots, item warranties, printable receipt preview, and receipt reprint from sales history.
- **Buyback:** customer, component, serial number, condition grade, agreed value, cash or store-credit payout and test result. A tested, non-defective item is added to stock; untested items remain out of the catalog.
- **Customers and devices:** customer profiles, store credit and customer-owned PC/laptop records.
- **Repair intake and service:** device intake and accessories, diagnostic fee, technician assignment, findings, parts request, labor estimate, recorded customer decision and approval channel/note, inventory allocation only after approval, waiting-for-parts queue with automatic allocation on restock, quality checklist, ready-for-pickup state, full payment capture, invoice, service-warranty expiry and printable receipt.
- **Customer and supplier history:** customer details with device, sales, buyback and repair history; supplier-linked restock log with quantity, cost, date and staff member.
- **Suppliers and reporting:** supplier registration, restock with cost/quantity history, configurable shop tax/markup/labor/reorder/service-warranty policies, date-filtered sales/profit/buyback/repair reports, turnaround/workload and low-stock/job alerts, and CSV export.
<<<<<<< HEAD
- **Access and storage:** manager, cashier and technician roles; MySQL persistence with transactions. Existing checkout-era role names are normalized to the new shop roles when loaded.
- **Shared data-entry UI:** catalog add/edit, staff/customer registration, shop policy edits, repair and payment details, and note prompts use the same designer-backed neumorphic `EntryDialogForm`, with text, password, dropdown, numeric, date, multiline, and image-path fields.

## Run the project

Open `CheckFix.slnx` in Visual Studio. The project currently targets `net10.0-windows` with WinForms. Create the `checkfix` database, then set `CHECKFIX_MYSQL`, for example:
=======
- **Access and storage:** manager, cashier and technician roles; optional MySQL persistence with transactions and in-memory demo fallback. Existing checkout-era role names are normalized to the new shop roles when loaded.
- **Shared data-entry UI:** catalog add/edit, staff/customer registration, shop policy edits, maintenance reports, reservation/checkout/payment details, and note prompts all use the same designer-backed neumorphic `EntryDialogForm`, with text, password, dropdown, numeric, date, multiline, and image-path fields.

## Run the project

Open `CheckFix.slnx` in Visual Studio. The project currently targets `net10.0-windows` with WinForms. MySQL is optional; create a database and set `CHECKFIX_MYSQL`, for example:
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

```text
Server=localhost;Port=3306;Database=checkfix;User ID=checkfix_app;Password=YOUR_PASSWORD;
```

<<<<<<< HEAD
The app uses the `checkfix` database regardless of a database name supplied in the connection string, creates/migrates the required tables at startup, and persists the current snapshot on close. Snapshot mode is intended for one app writer at a time. Create user accounts in the `users` table before attempting to sign in.
=======
The app creates/migrates the required tables at startup and persists the current snapshot on close. Snapshot mode is intended for one app writer at a time. Without MySQL, changes are in-memory and reset when the app closes.
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

## Prototype boundaries

- Quote approval records who confirmed, how, when and any note. It is a staff-entered record; there is no customer portal or digital signature.
- Supplier restocks are recorded against suppliers, but purchase orders, split tender and an external payment gateway are outside this desktop prototype.
<<<<<<< HEAD
- The MySQL migration and live printer preview still need a runtime walkthrough in the target Windows/MySQL setup.
- Legacy checkout/borrower database tables and models remain for migration compatibility with older installations. They are not part of the active customer, sales, inventory, or repair workflows.
=======
- This change was compile-checked. The MySQL migration and live printer preview still need a runtime walkthrough in the target Windows/MySQL setup.
- The old checkout/borrower classes remain in the codebase for migration compatibility, but are no longer the intended workflow.
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

## Build

```powershell
dotnet build CheckFix\CheckFix.csproj --no-restore
```
