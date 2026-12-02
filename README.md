# HelloSkin

Full-stack e-commerce platform with an integrated community portal, developed as a team project by five students.

**Live demo:** https://helloskin-yordanos-app-dqa0h8fch0gpcxam.swedencentral-01.azurewebsites.net

## Screenshots

**Home page**
![Home page](home.png)

**Product catalogue**
![Product catalogue](products.png)

**Product page with reviews**
![Product page with reviews](product-detail.png)

**Community forum with nested replies**
![Community forum with nested replies](forum.png)

**Admin dashboard (role-based access)**
![Admin dashboard](admin.png)

## Features
- Product catalogue with categories, search, sorting, reviews and favourites
- Shopping cart and checkout with order history
- User accounts with profiles, profile pictures and the ability to follow other users
- Community forum with threads, comments and nested replies
- Admin area for managing products, categories, orders and users
- Role-based access (Admin / Customer) with ASP.NET Core Identity

## Tech stack
- C# / .NET 10, ASP.NET Core MVC
- Entity Framework Core
- SQL Server (Azure SQL Database)
- Razor Views, HTML, CSS, JavaScript
- Azure App Service, CI/CD with GitHub Actions

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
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
3. Run the application:
   ```bash
   dotnet run
   ```

On startup, the application creates the database tables if they do not exist and seeds the Admin and Customer roles along with two test accounts (`admin@ehandel.se` and `kund@ehandel.se`).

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

## Deployment (individual work)
After the course, I deployed my own copy of the application to Azure:
- Set up Azure App Service and Azure SQL Database, with secrets managed through environment variables
- Built a CI/CD pipeline with GitHub Actions that publishes the app on every push to `master`
- Upgraded the project from .NET 9 to .NET 10
- Made startup resilient to the serverless database waking from pause, and automated table creation and seeding
- Fixed a bug where uploaded product images were never saved, caused by the image field missing from model binding

## Team
Developed in a team of five.
