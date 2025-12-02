using Microsoft.AspNetCore.Mvc;
using Models; 
using System.Collections.Generic;
using System.Linq;

namespace Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var employes = new List<Employe>
            {
                new Employe { Nom = "Fall", Poste = "Cadre", Salaire = 600 },
                new Employe { Nom = "Moussa", Poste = "Secrétaire", Salaire = 300 },
                new Employe { Nom = "Seynabou", Poste = "Manager", Salaire = 800 }
            };

            var departements = new List<Departement>
            {
                new Departement { Nom = "Informatique" },
                new Departement { Nom = "Ressources Humaines" },
                new Departement { Nom = "Comptabilité" },
                new Departement { Nom = "Marketing" }
            };

            ViewData["TotalEmployes"] = employes.Count;
            ViewData["TotalDepartements"] = departements.Count;
            ViewData["Employes"] = employes;
            ViewData["Departements"] = departements;

            return View();
        }
    }
}
