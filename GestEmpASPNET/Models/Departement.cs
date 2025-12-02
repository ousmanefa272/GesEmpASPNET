using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;

namespace Models
{
    public class Departement
    {
         public int Id {get;set;}
         [Required(ErrorMessage="Le nom est obligatoire")]
         [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
         
         public string Nom {get;set;}=null!;

         public DateTime DateCreation{get;set;}= DateTime.Now;

         public bool IsActive {get;set;}= false;



    }
}