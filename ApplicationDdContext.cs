using Kanbapp.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kanbapp
{
    public class ApplicationDdContext : IdentityDbContext 
    {
        public ApplicationDdContext(DbContextOptions options) : base(options)
        {
            
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<Tarea>(entity =>
        //    {
        //        entity.Property(e => e.Titulo)
        //            .IsRequired()
        //            .HasMaxLength(250);
        //    });
        //}

        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Paso> Pasos { get; set; }
        public DbSet<ArchivoAdjunto> ArchivosAdjuntos { get; set; }

    }
}
