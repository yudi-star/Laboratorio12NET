using Laboratorio12NET.Domain;
using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio12NET.Services
{
    public class EstudianteService
    {
        private readonly AppDbContext _context;

        public EstudianteService(AppDbContext context)
        {
            _context = context;
        }

        public string Crear(EstudianteRequest request)
        {
            var estudiante = new Estudiante
            {
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Email = request.Email,
                Telefono = request.Telefono,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            _context.Estudiantes.Add(estudiante);
            _context.SaveChanges();
            return "Estudiante registrado correctamente.";
        }

        public List<EstudianteResponse> ObtenerTodos()
        {
            var response = _context.Estudiantes
                .Where(e => e.Activo == true)
                .Select(e => new EstudianteResponse
                {
                    IdEstudiante = e.IdEstudiante,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Email = e.Email,
                    Telefono = e.Telefono,
                    FechaRegistro = e.FechaRegistro
                }).ToList();

            return response;
        }

        public EstudianteResponse ObtenerPorId(int id)
        {
            var estudiante = _context.Estudiantes
                .Where(e => e.IdEstudiante == id && e.Activo == true)
                .Select(e => new EstudianteResponse
                {
                    IdEstudiante = e.IdEstudiante,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Email = e.Email,
                    Telefono = e.Telefono,
                    FechaRegistro = e.FechaRegistro
                }).FirstOrDefault();

            return estudiante;
        }
    }
}
