using Laboratorio12NET.Domain;
using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Models.Request;

namespace Laboratorio12NET.Services
{
    public class MatriculaService
    {
        private readonly AppDbContext _context;

        public MatriculaService(AppDbContext context)
        {
            _context = context;
        }

        public string Crear(MatriculaRequest request)
        {
            var estudianteExiste = _context.Estudiantes
                .Any(e => e.IdEstudiante == request.IdEstudiante && e.Activo == true);

            if (!estudianteExiste)
                return "El estudiante especificado no existe o no está activo.";

            var cursoExiste = _context.Cursos
                .Any(c => c.IdCurso == request.IdCurso && c.Activo == true);

            if (!cursoExiste)
                return "El curso especificado no existe o no está activo.";

            var matricula = new Matricula
            {
                IdEstudiante = request.IdEstudiante,
                IdCurso = request.IdCurso,
                FechaMatricula = DateTime.Now,
                Estado = request.Estado,
                MontoTotal = request.MontoTotal
            };

            _context.Matriculas.Add(matricula);
            _context.SaveChanges();
            return "Matrícula registrada correctamente.";
        }
    }
}
