using Microsoft.AspNetCore.Mvc;
using Models; 
using System.Collections.Generic;

namespace Controllers
{
    public class DepartementController : Controller
    {
        public IActionResult Index()
        {
            
            var departements = new List<Departement>
            {
                new Departement { Nom = "Informatique" },
                new Departement { Nom = "Ressources Humaines" },
                new Departement { Nom = "Comptabilité" },
                new Departement { Nom = "Marketing" }
            };

            
            return View(departements);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
