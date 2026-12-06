using HackerTerminal.Contracts;
using HackerTerminal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.ViewComponents;

/// <summary>
/// Petit bloc affiché dans le menu : pseudo, titre de rang, XP et progression
/// vers le rang suivant. Utilisé dans _Layout.cshtml.
/// </summary>
public class RangJoueurViewComponent : ViewComponent
{
    private readonly HackerDbContext _db;

    public RangJoueurViewComponent(HackerDbContext db) => _db = db;

    public IViewComponentResult Invoke()
    {
        var joueurId = HttpContext.Session.GetInt32(SessionKeys.JoueurId);
        if (joueurId == null) return Content("");

        try
        {
            var joueur = _db.Joueurs.AsNoTracking().FirstOrDefault(j => j.Id == joueurId);
            if (joueur == null) return Content("");
            return View(joueur);
        }
        catch
        {
            // Le menu ne doit jamais faire planter une page
            return Content("");
        }
    }
}
