using HabitGarden.Data;
using HabitGarden.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=habitgarden.db"));
builder.Services.AddScoped<HabitService>();

var app = builder.Build();

// Creates the SQLite database file on first run
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Habits}/{action=Index}/{id?}");

app.Run();
