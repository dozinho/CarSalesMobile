# CarSales Unified Database

This folder contains everything needed to provision a single MySQL schema that both the Blazor (server) app and the Xamarin (mobile) client work against.

## Provisioning Steps

1. **Install MySQL 8+** locally or make sure you have access to a remote instance.
2. **Run the provisioning script** (drops any existing `car_sales_unified_db`, recreates it, sets up credentials, and seeds the `MobileUsers` table used by Xamarin):
   ```bash
   mysql -u root -p < SharedDatabase/create_car_sales_unified_database.sql
   ```
3. **Update credentials if needed**:
   - Database: `car_sales_unified_db`
   - User: `cars_unified`
   - Password: `CarsUnified@2024!`
   - Port: `3306`
4. **Create the schema + seed data via EF Core migrations** (run this now and whenever the model changes):
   ```bash
   cd CarSales_blazor/CarSales/CarSales
   dotnet ef database update
   ```

## Connection Strings

**Blazor (`appsettings*.json`):**
```
Server=localhost;Database=car_sales_unified_db;User=cars_unified;Password=CarsUnified@2024!;Port=3306;
```

**Xamarin (`CarSalesXamarin/CarSalesXamarin/CarSalesXamarin/config.json`):**
```json
{
  "MySql": {
    "Server": "10.0.2.2",
    "Database": "car_sales_unified_db",
    "User": "cars_unified",
    "Password": "CarsUnified@2024!",
    "Port": 3306,
    "SslMode": "Preferred",
    "AllowPublicKeyRetrieval": true
  }
}
```

Change the host/port/user/password values to match your environment and re-run the apps.

## What the Script Does

- Drops any existing `car_sales_unified_db`, recreates it, and grants the `cars_unified` login the required privileges (localhost + remote).
- Creates a lightweight `MobileUsers` table with plain-text passwords for the Xamarin prototype and seeds the default admin/user rows so the mobile app can authenticate without the ASP.NET Identity hash.
- Leaves the official schema creation (Identity tables, `Cars`, etc.) to the Blazor project. After running the script, execute `dotnet ef database update` (or start the Blazor app) so EF Core creates/updates the real tables and seeds demo data for the web app.

Whenever you rerun the script, the database resets (including `MobileUsers` seeds). Remember to rerun migrations to rebuild the Identity schema afterwards.

