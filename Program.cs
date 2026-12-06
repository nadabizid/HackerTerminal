using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Filtres;
using HackerTerminal.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Règles d'accès sur toutes les pages : connexion obligatoire, admin = tableau de bord uniquement
builder.Services.AddControllersWithViews(options => options.Filters.Add<AccesFilter>());

// --- Base de données MySQL (XAMPP) via EF Core, comme au TP3 ---
var connexion = builder.Configuration.GetConnectionString("HackerDb");
builder.Services.AddDbContext<HackerDbContext>(options =>
    options.UseMySql(connexion, ServerVersion.AutoDetect(connexion)));

// --- Session : garde le joueur connecté, la mission et le dossier courant ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// =====================================================================
//  INJECTION DE DÉPENDANCES : les vraies classes des 3 parties
// =====================================================================

// Samar : accès aux missions et aux fichiers
builder.Services.AddScoped<INoeudRepository, NoeudRepository>();

// Eya : moteur du terminal
builder.Services.AddScoped<ITerminalService, TerminalService>();

// Samar : joueurs et progression
builder.Services.AddScoped<IProgressionService, ProgressionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();          // doit être après UseRouting et avant les contrôleurs
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
