using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Models;

namespace MVCAlumnos.Data
{
    // 1. CAMBIO CRÍTICO: Ahora heredamos de IdentityDbContext en lugar de DbContext
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Alumnos> Alumnos { get; set; }
        public DbSet<AlumnoMateria> AlumnoMaterias { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Profesor> Profesores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 2. CRÍTICO: Siempre debemos llamar al base.OnModelCreating cuando usamos Identity
            // Si no lo hacemos, las tablas de usuarios (AspNetUsers, etc.) darán error.
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AlumnoMateria>()
                .HasKey(am => new { am.AlumnoId, am.MateriaId });

            modelBuilder.Entity<AlumnoMateria>()
                .HasOne(am => am.Alumno)
                .WithMany(a => a.AlumnoMaterias)
                .HasForeignKey(am => am.AlumnoId);

            modelBuilder.Entity<AlumnoMateria>()
                .HasOne(am => am.Materia)
                .WithMany(m => m.AlumnoMaterias)
                .HasForeignKey(am => am.MateriaId);

            modelBuilder.Entity<Materia>()
                .HasOne(m => m.Profesor)
                .WithMany(p => p.Materias)
                .HasForeignKey(m => m.ProfesorId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}