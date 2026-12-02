using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
            await db.Database.EnsureCreatedAsync();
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
