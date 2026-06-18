using Laboratorio12NET.Domain;
using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Models.Request;

namespace Laboratorio12NET.Services
{
    public class InstructorService
    {
        private readonly AppDbContext _context;

        public InstructorService(AppDbContext context)
        {
            _context = context;
        }

        public string Crear(InstructorRequest request)
        {
            var instructor = new Instructor
            {
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Especialidad = request.Especialidad,
                Email = request.Email,
                Activo = true
            };

            _context.Instructores.Add(instructor);
            _context.SaveChanges();
            return "Instructor registrado correctamente.";
        }
    }
}
