using Laboratorio12NET.Domain;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio12NET.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Instructor> Instructores { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PKs explícitas
            modelBuilder.Entity<Estudiante>().HasKey(e => e.IdEstudiante);
            modelBuilder.Entity<Instructor>().HasKey(i => i.IdInstructor);
            modelBuilder.Entity<Curso>().HasKey(c => c.IdCurso);
            modelBuilder.Entity<Matricula>().HasKey(m => m.IdMatricula);
            modelBuilder.Entity<Pago>().HasKey(p => p.IdPago);

            // Estudiante
            modelBuilder.Entity<Estudiante>()
                .Property(e => e.Nombres).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Estudiante>()
                .Property(e => e.Apellidos).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Estudiante>()
                .Property(e => e.Email).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<Estudiante>()
                .Property(e => e.Telefono).HasMaxLength(20);

            // Instructor
            modelBuilder.Entity<Instructor>()
                .Property(i => i.Nombres).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Instructor>()
                .Property(i => i.Apellidos).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Instructor>()
                .Property(i => i.Email).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<Instructor>()
                .Property(i => i.Especialidad).HasMaxLength(100);

            // Curso
            modelBuilder.Entity<Curso>()
                .Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<Curso>()
                .Property(c => c.Precio).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Curso>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Cursos)
                .HasForeignKey(c => c.IdInstructor);

            // Matricula
            modelBuilder.Entity<Matricula>()
                .Property(m => m.Estado).HasMaxLength(50);
            modelBuilder.Entity<Matricula>()
                .Property(m => m.MontoTotal).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Estudiante)
                .WithMany(e => e.Matriculas)
                .HasForeignKey(m => m.IdEstudiante);
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.IdCurso);

            // Pago
            modelBuilder.Entity<Pago>()
                .Property(p => p.Monto).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Pago>()
                .Property(p => p.MetodoPago).HasMaxLength(50);
            modelBuilder.Entity<Pago>()
                .Property(p => p.EstadoPago).HasMaxLength(50);
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Matricula)
                .WithMany(m => m.Pagos)
                .HasForeignKey(p => p.IdMatricula);
        }
    }
}