using System.Collections.Generic;
using Models; 

namespace Services
{
    public interface IDepartementServices
    {
        bool AddDepartement(Departement departement);
        bool UpdateDepartement(Departement departement);
        bool DeleteDepartement(int id);
        Departement? GetDepartementById(int id);
        List<Departement> GetAllDepartements();
    }
}
