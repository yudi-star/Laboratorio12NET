using Laboratorio12NET.Domain;
using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Models.Response;

namespace Laboratorio12NET.Services
{
    public class CursoService
    {
        private readonly AppDbContext _context;

        public CursoService(AppDbContext context)
        {
            _context = context;
        }

        public string Crear(CursoRequest request)
        {
            var instructorExiste = _context.Instructores
                .Any(i => i.IdInstructor == request.IdInstructor && i.Activo == true);

            if (!instructorExiste)
                return "El instructor especificado no existe o no está activo.";

            var curso = new Curso
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                DuracionHoras = request.DuracionHoras,
                IdInstructor = request.IdInstructor,
                Activo = true
            };

            _context.Cursos.Add(curso);
            _context.SaveChanges();
            return "Curso registrado correctamente.";
        }

        public List<CursoResponse> ObtenerTodos()
        {
            var response = _context.Cursos
                .Where(c => c.Activo == true)
                .Select(c => new CursoResponse
                {
                    IdCurso = c.IdCurso,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Precio = c.Precio,
                    DuracionHoras = c.DuracionHoras,
                    NombreInstructor = c.Instructor.Nombres + " " + c.Instructor.Apellidos
                }).ToList();

            return response;
        }
    }
}
