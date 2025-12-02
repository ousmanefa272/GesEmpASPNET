using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GestEmpDbContext: DbContext
    {
       public DbSet<Departement> Departements { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    
    modelBuilder.Entity<Departement>(entity =>
    {
        entity.ToTable("departement");      
        entity.HasKey(d => d.Id);           

        
        entity.Property(d => d.Nom)         
              .IsRequired()                 
              .HasMaxLength(100);           
    });
}



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(
            "server=localhost;Port=3306;Database=GesEmpDB;user=root;password=;", 
            new MySqlServerVersion(new Version(10, 4, 32)) 
        );
    }














    }

   







}