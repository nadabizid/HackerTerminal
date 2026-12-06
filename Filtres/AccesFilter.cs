using HackerTerminal.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HackerTerminal.Filtres;

// =====================================================================
//  AccesFilter : règles d'accès appliquées à TOUTES les pages du site
//  (enregistré dans Program.cs).
//  - Sans compte : seules les pages de connexion / inscription sont accessibles.
//  - Le compte admin (enseignant) n'a accès qu'au tableau de bord.
// =====================================================================
public class AccesFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var controleur = context.RouteData.Values["controller"]?.ToString() ?? "";
        var action = context.RouteData.Values["action"]?.ToString() ?? "";

        // Pages toujours accessibles : connexion, inscription, déconnexion, page d'erreur
        if (controleur == "Compte" || (controleur == "Home" && action == "Error"))
            return;

        var session = context.HttpContext.Session;
        var joueurId = session.GetInt32(SessionKeys.JoueurId);
        var pseudo = session.GetString(SessionKeys.Pseudo);
        bool estApi = context.HttpContext.Request.Path.StartsWithSegments("/api");

        // 1. Pas connecté : direction la page de connexion
        if (joueurId == null)
        {
            context.Result = estApi
                ? new UnauthorizedResult()
                : new RedirectToActionResult("Connexion", "Compte", null);
            return;
        }

        // 2. L'admin ne joue pas : il n'a accès qu'au tableau de bord
        if (pseudo == "admin" && controleur != "TableauBord")
        {
            context.Result = estApi
                ? new StatusCodeResult(403)
                : new RedirectToActionResult("Index", "TableauBord", null);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
