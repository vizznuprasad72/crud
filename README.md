# Student Manager — ASP.NET Core MVC CRUD Application

A clean ASP.NET Core MVC web application for managing student records using **Microsoft SQL Server** and **Microsoft.Data.SqlClient (ADO.NET)** directly (no Entity Framework Core), with **Razor Views (`.cshtml`)** for all user interactions.

## Features

- **Create**: Add a new student record with client-side and server-side validation.
- **Read**: View all students in a responsive table, search by name, department, or class, and view individual student details.
- **Update**: Edit existing student information with pre-populated forms and validation.
- **Delete**: Confirm and permanently remove a student record using an anti-forgery-protected POST action.
- **Direct ADO.NET**: Uses parameterized SQL queries via `Microsoft.Data.SqlClient` inside a clean `IStudentRepository` / `StudentRepository` layer.

## Tech Stack

- **.NET 10** (ASP.NET Core MVC, Razor Views)
- **Microsoft SQL Server** (Express / LocalDB / Standard)
- **Microsoft.Data.SqlClient** `6.1.3` (ADO.NET)
- **Bootstrap 5** & jQuery Unobtrusive Validation

## Project Structure

```text
crudoperations2.0/
├── crudoperations2.0.slnx          # Solution file
├── database/
│   ├── schema.sql                  # Idempotent DB & Students table script
│   └── seed.sql                    # Optional sample data script
├── crudoperations2.0/
│   ├── Controllers/
│   │   ├── HomeController.cs       # Redirects to Student/Index & handles Error view
│   │   └── StudentController.cs    # CRUD MVC controller actions
│   ├── Data/
│   │   ├── IStudentRepository.cs   # Repository interface
│   │   └── StudentRepository.cs    # ADO.NET (Microsoft.Data.SqlClient) implementation
│   ├── Models/
│   │   ├── ErrorViewModel.cs
│   │   └── StudentModel.cs         # Student entity with validation annotations
│   ├── Views/
│   │   ├── Shared/                 # _Layout, Error, _ValidationScriptsPartial
│   │   └── Student/                # Index, Details, Create, Edit, Delete, _StudentFormFields
│   ├── wwwroot/                    # Static assets (CSS, JS, Bootstrap, jQuery)
│   ├── appsettings.json            # Default SQL Server connection string
│   └── Program.cs                  # App configuration & dependency injection
└── README.md
```

## Setup Instructions

### 1. Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or Visual Studio 2022/2026 with ASP.NET workload)
- Microsoft SQL Server (SQLEXPRESS, LocalDB, or SQL Server Developer/Standard Edition)

### 2. Set Up the Database

Run [`database/schema.sql`](database/schema.sql) in SQL Server Management Studio (SSMS) or via `sqlcmd`:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -i "database\schema.sql"
```

*(Optional)* Insert sample student rows with [`database/seed.sql`](database/seed.sql):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -i "database\seed.sql"
```

The `dbo.Students` table schema:

| Column     | Type            | Constraints                 |
| ---------- | --------------- | --------------------------- |
| Id         | `INT`           | `PRIMARY KEY IDENTITY(1,1)` |
| Name       | `NVARCHAR(100)` | `NOT NULL`                  |
| Age        | `INT`           | `NOT NULL`, `CHECK (1..120)`|
| Department | `NVARCHAR(100)` | `NOT NULL`                  |
| Class      | `NVARCHAR(100)` | `NOT NULL`                  |

### 3. Configure the Connection String

Update `ConnectionStrings:DefaultConnection` in `crudoperations2.0/appsettings.json` to match your SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=.\\SQLEXPRESS;Initial Catalog=damdom;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False"
}
```

### 4. Run the Application

From the repository root:

```powershell
dotnet restore
dotnet build
dotnet run --project crudoperations2.0/crudoperations2.0.csproj
```

Then open the URL shown in the console (default: `http://localhost:5294` or `https://localhost:7203`).

Or open `crudoperations2.0.slnx` in Visual Studio and press **F5**.

## Git & Collaboration Workflow

1. Create a remote repository on GitHub / Azure DevOps / GitLab.
2. Link and push your local repository:

```powershell
git remote add origin <your-repository-url>
git push -u origin main
```

3. Grant repository access (Collaborator / Developer) to:
   - **Harshad**: `harshad.kattil@claysys.com`
   - **Nithin Vijayakumar**: `nithin.vijayakumar@claysys.net`
4. Commit and push daily as you make changes:

```powershell
git add .
git commit -m "Describe your daily progress"
git push
```
