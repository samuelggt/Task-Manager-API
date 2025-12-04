using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor: recibe opciones de configuración para la base de datos
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets representan las tablas en la base de datos
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        // Configuración avanzada de modelos y relaciones
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Configuración de TaskItem ----------
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.AssignedUser)   // Un TaskItem tiene un AssignedUser
                .WithMany(u => u.Tasks)        // Un User puede tener muchas Tasks
                .HasForeignKey(t => t.AssignedUserId) // La FK en TaskItem
                .OnDelete(DeleteBehavior.Restrict);   // No borrar tareas al borrar el usuario

            // ---------- Configuración de Project ----------
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Owner)         // Un Project tiene un Owner
                .WithMany(u => u.Projects)    // Un User puede tener muchos Projects
                .HasForeignKey(p => p.OwnerId)// La FK en Project
                .OnDelete(DeleteBehavior.Cascade);   // Borrar proyectos al borrar el usuario
        }
    }
}
