using Microsoft.AspNetCore.Mvc;
using Models; 
using System.Collections.Generic;

namespace Controllers
{
    public class EmployeController : Controller
    {
        public EmployeController()
        {
        }

        public IActionResult Index()
        {
            var employes = new List<Employe>
            {
                new Employe { Nom = "Fall", Poste = "Cadre", Salaire = 600 },
                new Employe { Nom = "Moussa", Poste = "Secrétaire", Salaire = 300 },
                new Employe { Nom = "Seynabou", Poste = "Manager", Salaire = 800 }
            };

            
            return View(employes);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
