using Models; 
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;





namespace Models
{
    public class Employe
    {
        public string Nom { get; set; } = string.Empty;
        public string Poste { get; set; } = string.Empty;
        public double Salaire { get; set; }
    }
}
