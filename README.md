# CureAndCare – Pharmacy Management System

A web-based pharmacy management system that streamlines daily pharmacy operations: managing medicines, suppliers, customers, employees, inventory, and invoices, with a dashboard and sales/inventory reports. Built with **ASP.NET Core MVC (.NET 8)** and **Entity Framework Core** as a graduation project at the Faculty of Computers and Artificial Intelligence, Fayoum University.

## Features

- **Authentication & profiles:** sign up, sign in, and profile editing using ASP.NET Core Identity, with an access-denied page for restricted areas
- **Medicine management:** add, edit, delete, and view details of medicines
- **Categories:** organize medicines by category and browse the medicines in each category
- **Suppliers & customers:** manage supplier and customer records, including each customer's purchase history
- **Employees:** manage employees, search them, and view the invoices each employee issued
- **Invoicing:** create invoices with multiple items, browse invoices, and view invoice details
- **Dashboard alerts:** expired medicines, low-stock medicines, and out-of-stock medicines
- **Reports:** inventory report, sales report, and revenue report


## Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Language | C# |
| ORM | Entity Framework Core (Code-First, Migrations) |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor Views, HTML, CSS, JavaScript, Bootstrap, jQuery Validation |

## Architecture

The project follows the **MVC pattern**, with **ViewModels** used to shape the data sent to the views (invoices, reports, dashboard, sign-in/sign-up, and more) and a shared `BaseController` for common controller logic.

```
Pharmacy/
├── Controllers/     # Account, Category, Customer, Dashboard, Employee, Home,
│                    # Invoice, Med, Profile, Report, Supplier
├── Models/          # Med, Category, Supplier, Customer, Invoice, InvoiceItem,
│                    # MedicineStock, Employee, User, AppDbContext
├── ViewModels/      # Invoice, reports, dashboard, auth, and profile view models
├── Views/           # Razor views for each controller
├── Migrations/      # EF Core migrations
└── wwwroot/         # CSS, JavaScript, images, and client libraries
```

<img width="891" height="912" alt="Sign in " src="https://github.com/user-attachments/assets/296a073b-e0c4-43a3-bd08-c79d2ea3757b" />
<img width="1132" height="917" alt="Sign Up " src="https://github.com/user-attachments/assets/673a87c4-027d-4b01-baab-4474194d0e08" />
<img width="1047" height="913" alt="Sign up (show checks)" src="https://github.com/user-attachments/assets/d96a08bd-474b-4f59-b3e0-4fc2235a41ab" />
<img width="1070" height="918" alt="Sign up (With data)" src="https://github.com/user-attachments/assets/59d89d48-2555-4d34-baeb-b9de9e317671" />
<img width="1032" height="920" alt="Complete_Restration" src="https://github.com/user-attachments/assets/5bac9e98-7058-4760-8d9b-0ec39f29298f" />
<img width="778" height="912" alt="Sign in (As Employee)" src="https://github.com/user-attachments/assets/0caa3a44-560b-44d7-a803-45e628a40edb" />
<img width="1913" height="921" alt="Dashboard of Employee" src="https://github.com/user-attachments/assets/dae592b3-f605-4c6b-b75b-66c89c170025" />
<img width="1901" height="972" alt="All Customer " src="https://github.com/user-attachments/assets/961bb9d7-4fbf-485d-a240-3b5f39b02497" />
<img width="1897" height="912" alt="Edit Customer" src="https://github.com/user-attachments/assets/b6dd8907-cf04-4884-9eae-fe5ee9ee1482" />
<img width="1912" height="917" alt="View Pruchers of Customer" src="https://github.com/user-attachments/assets/0daa0b60-9c7f-4522-bc26-528e21b59de0" />
<img width="1913" height="927" alt="Delete Customer " src="https://github.com/user-attachments/assets/4a6f6b43-b3ec-4030-8a92-57886288dd52" />
<img width="1907" height="911" alt="AddMediein (1)" src="https://github.com/user-attachments/assets/1b54f8bd-325c-479b-b2bc-c98d853c899f" />
<img width="1542" height="907" alt="AddMediein (2)" src="https://github.com/user-attachments/assets/288ad41c-279f-43e2-ba4f-a63fbd2aaf32" />
<img width="1915" height="926" alt="Show All Medicien " src="https://github.com/user-attachments/assets/96b0244c-f130-41b7-92a2-42bdc07a849b" />
<img width="1531" height="927" alt="Search by Name" src="https://github.com/user-attachments/assets/6fad654d-9f5f-409c-8f3b-83defadc93df" />
<img width="1536" height="915" alt="Edit Medicien " src="https://github.com/user-attachments/assets/fb0d5c2f-c497-4e6b-93ba-fd8bfefb8f6a" />
<img width="1535" height="920" alt="Delete Med" src="https://github.com/user-attachments/assets/7c217289-8036-43a4-bcfe-c0e5626277c7" />
<img width="1543" height="927" alt="Details of  Med(1)" src="https://github.com/user-attachments/assets/9df13495-5cd6-4ae6-b246-c81b0b1eed17" />
<img width="1537" height="912" alt="Add Suplier" src="https://github.com/user-attachments/assets/a4862ef0-8f4d-4249-990f-88867e0b1e10" />
<img width="1530" height="917" alt="Show All Supplier" src="https://github.com/user-attachments/assets/57cf5dfa-8aba-48e8-b91f-b1d618fa933b" />
<img width="1560" height="922" alt="Profile of Employee Who Login" src="https://github.com/user-attachments/assets/e8d09b72-d22c-4a57-94ad-03cf7cf10117" />
<img width="1533" height="910" alt="Edit Supplier" src="https://github.com/user-attachments/assets/ed2ad54e-fa58-41a9-a017-1fb349f69ffc" />
<img width="1902" height="922" alt="Log out" src="https://github.com/user-attachments/assets/052f09d9-03cd-4948-b99e-9b8b757d8a35" />
<img width="760" height="907" alt="Sign in (As Admin)" src="https://github.com/user-attachments/assets/01d79d0f-8722-4d5d-a490-2c65a4bf02cb" />
<img width="1572" height="922" alt="Dashboard of (2)" src="https://github.com/user-attachments/assets/31802f8b-b2bc-4f74-a87a-d6d6f783770f" />
<img width="1890" height="913" alt="All Category (Special of Admin)" src="https://github.com/user-attachments/assets/565d5703-d09e-41d7-994a-b5e4ee21c3fe" />
<img width="1532" height="916" alt="Edit Category" src="https://github.com/user-attachments/assets/71b94ef3-a26d-4446-8758-6ed99a61d385" />
<img width="1542" height="912" alt="Delete Category" src="https://github.com/user-attachments/assets/c10f2610-557c-4811-ad6e-6a07e2d75d3d" />
<img width="1543" height="922" alt="View Medicien of spasific Category" src="https://github.com/user-attachments/assets/8df606ba-e7a3-4361-8ef3-2541c5f56ef5" />
<img width="1527" height="916" alt="If they Are Meds for category" src="https://github.com/user-attachments/assets/840bee12-c174-4bef-b5cd-a7101b6ffccd" />
<img width="1552" height="920" alt="Out of stock Medicien" src="https://github.com/user-attachments/assets/71c5c969-a83c-4a44-b814-d118493f0ca5" />
<img width="1546" height="920" alt="Search of Meds out of stock " src="https://github.com/user-attachments/assets/3b3f78a6-2e90-4c79-bb85-6dd599fb6e28" />
<img width="1541" height="918" alt="Expired Medicien" src="https://github.com/user-attachments/assets/e4dfe237-1711-40fc-bf33-e2ee782e7d18" />
<img width="1552" height="905" alt="Low stock of Meds" src="https://github.com/user-attachments/assets/7f17c08c-0a41-4df9-8393-545c9e4bfad1" />
<img width="1551" height="925" alt="Search of Meds low stock " src="https://github.com/user-attachments/assets/c228366b-7a96-4c3a-bfec-5fce5bae6411" />
<img width="1890" height="920" alt="All Invoices" src="https://github.com/user-attachments/assets/0f9e0446-e141-44e8-9d66-494b0d248401" />
<img width="1487" height="888" alt="Invoice Details" src="https://github.com/user-attachments/assets/ac272d03-d092-4006-ab4f-6d39c1223294" />
<img width="1367" height="420" alt="Invoice Details(2)Meds" src="https://github.com/user-attachments/assets/66af2ea9-c956-4c20-8dd6-96d27c5ab272" />
<img width="1782" height="821" alt="Print Invoice" src="https://github.com/user-attachments/assets/3a8fc508-e350-4678-b514-291648676bb5" />
<img width="1530" height="911" alt="Add Invoice" src="https://github.com/user-attachments/assets/ac3976d3-cf1a-4cb7-bd23-7183bd4099ed" />
<img width="1503" height="917" alt="Add Invoice(1)" src="https://github.com/user-attachments/assets/405c1917-01b5-498a-b6d5-5ea33606b294" />
<img width="1902" height="915" alt="Sales Report Filter By spasific Day" src="https://github.com/user-attachments/assets/733aa45c-b252-41f2-80ac-8f6fda40a50e" />
<img width="1775" height="828" alt="Print Sale Report" src="https://github.com/user-attachments/assets/4e5cc415-5041-4459-a484-d5756abde08a" />
<img width="1887" height="927" alt="Stock Report" src="https://github.com/user-attachments/assets/cfd14a29-eaf2-4412-9fec-357108c27cec" />
<img width="1628" height="672" alt="Total Sales of Month" src="https://github.com/user-attachments/assets/1b0f5d66-1cb6-4da6-a78f-24e53a0bcd46" />
<img width="1636" height="727" alt="Pruchers Cost Per Day" src="https://github.com/user-attachments/assets/2ee3590e-b778-410d-8158-a9e55e2c2241" />
<img width="1611" height="670" alt="Pruchers Cost Per Day for spasicfc day" src="https://github.com/user-attachments/assets/f65210a5-ca24-4ea2-91ab-68dc87f60e38" />
<img width="1775" height="812" alt="Print Revenue Repory" src="https://github.com/user-attachments/assets/d074914d-6914-4258-be30-107604928340" />
<img width="1911" height="907" alt="Manage Pharmanistic" src="https://github.com/user-attachments/assets/6e9d57b6-3809-4cbd-817b-dbd75cf5a268" />
<img width="1568" height="912" alt="Edit Employee" src="https://github.com/user-attachments/assets/3889d17c-52bb-4afe-8127-c74f4d5af511" />
<img width="1541" height="625" alt="Delete Employee" src="https://github.com/user-attachments/assets/cbdadb40-7f6f-4ff2-946c-d6b99b71b815" />
<img width="1536" height="915" alt="Invoices Done by Employee Spasific" src="https://github.com/user-attachments/assets/ee115432-88d4-4475-873e-1d7f9179d340" />
<img width="1532" height="921" alt="If I want to promote this pharmacist to Admin" src="https://github.com/user-attachments/assets/fd81bca1-f92e-49c5-919d-bd115b2afb69" />
<img width="1533" height="910" alt="Search by Name in Employees" src="https://github.com/user-attachments/assets/8f7d1065-e2df-49f9-8e03-22393383b481" />
<img width="1906" height="921" alt="If Employee Not Authorized to Show thig Open Deniy Page" src="https://github.com/user-attachments/assets/d457408a-f19f-4632-8997-77d85cac2e04" />

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or a full instance)
- Visual Studio 2022 or VS Code

### Run locally

```bash
git clone https://github.com/mohamed-mostafa-ragab/Pharmacy.git
cd Pharmacy/Pharmacy
```

1. Set your connection string in `appsettings.Development.json` (or `appsettings.json`):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PharmacyDb;Trusted_Connection=True;"
   }
   ```

   <!-- Use the exact connection string key your Program.cs reads -->

2. Restore tools and apply the database migrations:

   ```bash
   dotnet tool restore
   dotnet ef database update
   ```

3. Run the application:

   ```bash
   dotnet run
   ```

4. Open the URL shown in the console and create an account from the **Sign Up** page.

## Author

**Mohamed Mostafa Ragab** – Backend .NET Developer

[GitHub](https://github.com/mohamed-mostafa-ragab) · [LinkedIn](#) · mohamedmostafaragab00@gmail.com
