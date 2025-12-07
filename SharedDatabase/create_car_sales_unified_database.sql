-- ============================================================================
-- CarSales Unified Database Setup Script (MySQL 8+)
-- Runs end-to-end schema provisioning so both the Blazor and Xamarin clients
-- work against the same data store.
--
-- Usage:
--   mysql -u root -p < SharedDatabase/create_car_sales_unified_database.sql
--
-- Connection String:
--   Server=localhost;Database=car_sales_unified_db;
--   User=cars_unified;Password=CarsUnified@2024!;Port=3306;
--
-- UPDATE the host/user/password/port values as needed for your environment.
-- ============================================================================

-- --------------------------------------------------------------------------
-- 1. Drop and recreate database to guarantee a clean state
-- --------------------------------------------------------------------------
-- DROP DATABASE IF EXISTS car_sales_unified_db;

CREATE DATABASE car_sales_unified_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE car_sales_unified_db;

-- --------------------------------------------------------------------------
-- 2. Create / grant dedicated login
-- --------------------------------------------------------------------------
DROP USER IF EXISTS 'cars_unified'@'localhost';
DROP USER IF EXISTS 'cars_unified'@'%';

CREATE USER 'cars_unified'@'localhost' IDENTIFIED BY 'CarsUnified@2024!';
CREATE USER 'cars_unified'@'%' IDENTIFIED BY 'CarsUnified@2024!';

GRANT ALL PRIVILEGES ON car_sales_unified_db.* TO 'cars_unified'@'localhost';
GRANT ALL PRIVILEGES ON car_sales_unified_db.* TO 'cars_unified'@'%';

FLUSH PRIVILEGES;

-- --------------------------------------------------------------------------
-- --------------------------------------------------------------------------
-- 3. MobileUsers table (plain text credentials for Xamarin prototype)
-- --------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS MobileUsers (
    Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    UserName VARCHAR(128) NOT NULL UNIQUE,
    Email VARCHAR(256) NOT NULL UNIQUE,
    PasswordPlain VARCHAR(256) NOT NULL,
    DisplayName VARCHAR(256) NULL,
    Role VARCHAR(32) NOT NULL DEFAULT 'User',
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO MobileUsers (UserName, Email, PasswordPlain, DisplayName, Role)
VALUES ('admin', 'admin@carsales.com', 'Admin123!', 'Administrator', 'Admin')
ON DUPLICATE KEY UPDATE PasswordPlain = VALUES(PasswordPlain), IsActive = 1;

INSERT INTO MobileUsers (UserName, Email, PasswordPlain, DisplayName, Role)
VALUES ('john', 'john@carsales.com', 'User123!', 'John Smith', 'User')
ON DUPLICATE KEY UPDATE PasswordPlain = VALUES(PasswordPlain), IsActive = 1;

-- --------------------------------------------------------------------------
-- 4. Helpful status output (Identity tables still created via EF Core)
-- --------------------------------------------------------------------------
SELECT 'car_sales_unified_db provisioned successfully.' AS Status;
SELECT 'Next: run dotnet ef database update (or start the Blazor app) to create Identity + Cars schema.' AS Info;

