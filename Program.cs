using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationContextConnection")));

// 2. IDENTITY
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
});

// ---  COOKIE POLICY ---
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => true; // Kräver samtycke
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});

// 3. CART + SESSION
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Viktigt: Session-cookien får köras även utan samtycke
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// --- MIDDLEWARE (i rätt ordning) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCookiePolicy(); // 
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Starta webbservern direkt, så att Azure ser att appen lever,
// och förbered databasen efteråt. Går något fel loggas det istället för att appen kraschar.
await app.StartAsync();

try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

    // Gratisdatabasen pausas när den inte används och tar en stund att vakna,
    // så vi försöker ansluta flera gånger.
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            app.Logger.LogInformation("Förbereder databasen, försök {Attempt}", attempt);
            await CreateTablesIfNeededAsync(db, app.Logger);
            break;
        }
        catch (Exception) when (attempt < 6)
        {
            await Task.Delay(TimeSpan.FromSeconds(10));
        }
    }

    await DbInitializer.SeedRolesAndUsersAsync(scope.ServiceProvider);
    app.Logger.LogInformation("Databasen är klar");
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Det gick inte att förbereda databasen");
}

await app.WaitForShutdownAsync();

// Skapar alla tabeller. Om en tidigare start bara hann skapa en del av dem
// rensas schemat först, så att databasen alltid blir komplett.
static async Task CreateTablesIfNeededAsync(ApplicationContext db, ILogger logger)
{
    const string schema = "CstUserMngt";

    var expected = db.Model.GetEntityTypes()
        .Select(e => e.GetTableName())
        .Where(name => name != null)
        .Distinct()
        .ToList();

    var existing = await db.Database
        .SqlQueryRaw<string>(
            "SELECT t.name AS Value FROM sys.tables t JOIN sys.schemas s ON t.schema_id = s.schema_id WHERE s.name = {0}",
            schema)
        .ToListAsync();

    if (expected.All(name => existing.Contains(name!)))
    {
        logger.LogInformation("Alla tabeller finns redan");
        return;
    }

    if (existing.Count > 0)
    {
        logger.LogWarning("Databasen är ofullständig, skapar om tabellerna");
        await db.Database.ExecuteSqlRawAsync(@"
            DECLARE @sql nvarchar(max) = N'';
            SELECT @sql += N'ALTER TABLE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) + N' DROP CONSTRAINT ' + QUOTENAME(f.name) + N';'
            FROM sys.foreign_keys f
            JOIN sys.tables t ON f.parent_object_id = t.object_id
            JOIN sys.schemas s ON t.schema_id = s.schema_id
            WHERE s.name = 'CstUserMngt';
            SELECT @sql += N'DROP TABLE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) + N';'
            FROM sys.tables t
            JOIN sys.schemas s ON t.schema_id = s.schema_id
            WHERE s.name = 'CstUserMngt';
            EXEC sp_executesql @sql;");
    }

    await db.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
    logger.LogInformation("Tabellerna är skapade");
}
