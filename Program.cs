using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Fakes;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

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
//  INJECTION DE DÉPENDANCES : les 3 parties du projet
//  Pendant le développement : les FAKE (chacun teste sa partie seul).
//  Jour de l'intégration : commenter la ligne FAKE, décommenter la vraie.
// =====================================================================

// Partie Personne 3 : accès aux missions et aux fichiers
builder.Services.AddSingleton<INoeudRepository, FakeNoeudRepository>();
// builder.Services.AddScoped<INoeudRepository, NoeudRepository>();

// Partie Personne 1 : moteur du terminal
builder.Services.AddSingleton<ITerminalService, FakeTerminalService>();
// builder.Services.AddScoped<ITerminalService, TerminalService>();

// Partie Personne 3 : joueurs et progression
builder.Services.AddSingleton<IProgressionService, FakeProgressionService>();
// builder.Services.AddScoped<IProgressionService, ProgressionService>();

// ⚠️ À l'intégration, passer les 3 lignes en AddScoped (les vraies classes utilisent
//    HackerDbContext, qui est Scoped : un Singleton ne peut pas en dépendre).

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
