# HelloSkin

Full-stack e-commerce platform with an integrated community portal, developed as a team project by five students.

## Features
- Product catalogue with categories, reviews and favourites
- Shopping cart and checkout with order history
- User accounts with profiles, profile pictures and the ability to follow other users
- Community forum with threads, comments and nested replies
- Admin area for managing products, orders and users
- Role-based access (Admin / Customer) with ASP.NET Core Identity

## Tech stack
- C# / .NET 9, ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Razor Views, HTML, CSS, JavaScript
- Azure App Service

## Getting started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (e.g. SQL Server Express, LocalDB or Docker)

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/yordanosiyob/HelloSkin.git
   cd HelloSkin
   ```
2. Configure the connection string and seed user passwords with user secrets:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:ApplicationContextConnection" "<your-connection-string>"
   dotnet user-secrets set "SeedUsers:AdminPassword" "<password>"
   dotnet user-secrets set "SeedUsers:CustomerPassword" "<password>"
   ```
3. Apply the database migrations:
   ```bash
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

On first run, the application seeds the Admin and Customer roles along with two test accounts (`admin@ehandel.se` and `kund@ehandel.se`).

## My role
Full-stack developer and co-Scrum Master in a team of five, with primary responsibility for the backend of the community features.

**Backend (C#, ASP.NET Core, EF Core)**
- Designed and implemented RESTful endpoints for forum threads, comments and a user follow system, with full CRUD functionality
- Built nested comment replies for products and forum threads using self-referencing entity relationships
- Implemented authorization checks so users can only edit or delete their own content
- Managed database schema and EF Core migrations across SQL Server and SQLite

**Frontend (Razor Views, HTML, CSS)**
- Integrated backend endpoints with the user interface for forum, reviews and comments
- Improved form usability by preserving user input on validation errors

**Key challenges solved**
- Resolved a SQL Server multiple cascade paths error by configuring explicit delete behaviour in the data model
- Diagnosed and fixed build and runtime errors caused by faulty merges and missing migrations

**Team and process**
- Shared the Scrum Master role: led daily stand-ups, sprint planning and follow-ups in Jira
- Coordinated merges and pull requests across team members' branches

## Team
Developed in a team of five.
