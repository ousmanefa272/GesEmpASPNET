using System.Collections.Generic;
using System.Linq;
using Models;
using Data; 
namespace Services.Impl
{
    public class DepartementServices : IDepartementServices
    {
        private readonly GestEmpDbContext _context;

        public DepartementServices(GestEmpDbContext context)
        {
            _context = context;
        }

        public bool AddDepartement(Departement departement)
        {
            _context.Departements.Add(departement);
            return _context.SaveChanges() > 0;
        }

        public bool UpdateDepartement(Departement departement)
        {
            var dep = _context.Departements.Find(departement.Id);
            if (dep == null) return false;

            dep.Nom = departement.Nom;
            return _context.SaveChanges() > 0;
        }

        public bool DeleteDepartement(int id)
        {
            var dep = _context.Departements.Find(id);
            if (dep == null) return false;

            _context.Departements.Remove(dep);
            return _context.SaveChanges() > 0;
        }

        public Departement? GetDepartementById(int id)
        {
            return _context.Departements.Find(id);
        }

        public List<Departement> GetAllDepartements()
        {
            return _context.Departements.ToList();
        }
    }
}
