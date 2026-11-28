# EF Core Assignment - Navigation Properties

Three console projects (EF Core 8 + SQL Server LocalDB) that map relationships with navigation properties.

| Project | Relationships | Database |
|---|---|---|
| `ECommerceSystem` | Category 1-* Product, Customer 1-* Order, Order *-* Product via OrderDetail | `ECommerceDb` |
| `LibrarySystem` | Author 1-* Book, Book *-* Borrower via Loan | `LibraryDb` |
| `HealthCareSystem` | Patient *-* Doctor via Appointment | `HealthCareDb` |

Diagrams are in `docs/`. The LinkedIn article is `LinkedIn_Article_NavigationProperties.md`.

## Run
1. Open `EFCoreAssignment.sln` in Visual Studio.
2. Right-click a project > **Set as Startup Project**, then press Ctrl+F5.
   The app creates the database, seeds sample data and prints the related data using `Include`/`ThenInclude`.

## Using migrations (optional)
In **Package Manager Console**, set *Default project* to the project you want, then:
```
Add-Migration InitialCreate
Update-Database
```
If you already ran the app once (it uses `EnsureCreated`), drop that database first:
```
Drop-Database
```
