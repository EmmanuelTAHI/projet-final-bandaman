using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 🔗 Configuration de la connexion MySQL
builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseMySql(builder.Configuration.GetConnectionString("DefaultConnexion"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnexion"))));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();