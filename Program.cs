using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Data;
using TP1.Repositories;     
using TP1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Configuration DbContext (sans intercepteur)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



// Repository générique (pour toutes les entités)
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
// Services spécifiques
builder.Services.AddScoped<IMovieService, MovieService>();
var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// Permettre l'accès aux fichiers statiques (images uploadées)
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movie}/{action=Index}/{id?}");

app.Run();