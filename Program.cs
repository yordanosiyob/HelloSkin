```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    await db.Database.EnsureCreatedAsync();
    await DbInitializer.SeedRolesAndUsersAsync(scope.ServiceProvider);
}
```
