# Xamarin Replication Plan

Goal: reproduce every Blazor feature inside the Xamarin client while continuing to hit MySQL directly. This document inventories each Blazor screen/service and captures the SQL operations we need to mirror.

## Auth & Session

| Blazor Surface | Behavior | Required DB work |
| --- | --- | --- |
| `Account/Login` | Username/email + password, remember me, lockout state. | Query `AspNetUsers` by `NormalizedUserName` or `NormalizedEmail`, verify password using ASP.NET Identity v3 PBKDF2 hash stored in `PasswordHash`, update `AspNetUserTokens`/security stamp if we decide to support remember-me. |
| `Account/Register` | Create user, send email confirmation (currently immediate). | Insert new row in `AspNetUsers`, hash password, add `AspNetUserRoles` entry (default `User`). |
| `Account/ForgotPassword` | Email link to reset; Blazor uses Identity tokens. | For direct DB we will mimic: allow user to set new password after verifying email & temporary code (store in local table) **or** keep simple: update password if email exists after verifying via OTP screen. |
| `Profile` (if implemented) | Show display name, email, role, created date. | `SELECT DisplayName, Email, Role, CreatedAt FROM AspNetUsers WHERE Id=@id`. |
| Session state | `UserRoleService` caches role. | Maintain a singleton `SessionService` storing current `ApplicationUser`, `bool IsAdmin`. |

### Implementation notes
- Port the ASP.NET Identity password hasher to Xamarin (copy from `Microsoft.AspNetCore.Identity.PasswordHasher`). That lets mobile verify hashes without API.
- All reads/writes use parameterized SQL via `MySqlConnector` + Dapper.
- Remember-me can be mimicked via SecureStorage storing user id/token.

## Car Catalog (User Experience)

| Screen | Blazor reference | Operations to mirror |
| --- | --- | --- |
| Car list (home `/cars`) | `Components/Pages/Cars.razor` | `SELECT * FROM Cars WHERE IsActive=1 ORDER BY CreatedDate DESC`. Apply search (`Make`,`Model`,`Year`) and filters (`Price < 30000`, `Year >= 2022`, `FuelType`, etc.). |
| Car details | `CarDetails.razor` | `SELECT * FROM Cars WHERE Id=@id AND IsActive=1`. Show specs + seller contact. |
| Add car | `AddCar.razor` | INSERT row (columns as per `Car` entity) + set `CreatedBy`, `ApplicationUserId`. |
| Edit car | `EditCar.razor` | `SELECT` existing row, allow updates (including `IsActive`). UPDATE statement with all mutable columns, set `UpdatedDate=UTC_TIMESTAMP()`. |
| Delete car (soft delete) | `CarService.DeleteCarAsync` | `UPDATE Cars SET IsActive=0, UpdatedDate=UTC_TIMESTAMP() WHERE Id=@id`. |
| Metrics (counts/averages) | `CarService.GetTotalCarsCountAsync`, `GetAveragePriceAsync`, `GetUniqueMakesAsync` | `SELECT COUNT(*) FROM Cars WHERE IsActive=1`, etc., for dashboards or filters. |

## Admin Surfaces

| Screen | Behavior | SQL |
| --- | --- | --- |
| Admin Cars (`/admin/cars`) | List all cars (active+inactive), bulk select, delete/soft delete, navigate to edit. | `SELECT * FROM Cars ORDER BY CreatedDate DESC`, plus `IN` updates for bulk actions. |
| Admin Users (`/admin/users`) | Search, bulk delete (hard) or deactivate, show roles/status. | `SELECT * FROM AspNetUsers WHERE IsActive=1` (or include inactive), search by username/email, `UPDATE AspNetUsers SET IsActive=0 WHERE Id IN (...)`, `DELETE FROM AspNetUserRoles` + `DELETE FROM AspNetUsers` for hard delete. |
| Seed data utilities (`SeedDataService`) | Creates Admin/User roles & default users, seeds cars. | Xamarin doesn’t seed, but should respect same data set; we may expose an “Initialize demo data” admin option calling the SQL script if desired. |

## Supporting Services

| Blazor Service | Xamarin counterpart |
| --- | --- |
| `CarService` | `CarRepository` class issuing SQL queries listed above. |
| `UserRoleService` | `UserRepository` for pulling `AspNetUsers`, verifying role, admin checks. |
| `SeedDataService` | Not run on mobile; data already in DB. |

## Next Steps
1. Implement authentication service in Xamarin:
   - Port Identity password hashing (PBKDF2) logic.
   - Build `AuthService` with `LoginAsync`, `RegisterAsync`, `ResetPasswordAsync`.
   - UI: Login, Register, Forgot Password pages.
2. Build car list/detail/edit pages mirroring Blazor.
3. Add admin dashboards, bulk actions, confirmations.
4. QA: ensure CRUD affects shared DB and appears in Blazor instantly.

This document serves as the reference checklist to confirm every Blazor capability gets a matching Xamarin implementation without duplicating data.






