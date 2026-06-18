using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio12NET.Controllers
{
    [ApiController]
    [Route("api/estudiantes")]
    public class EstudianteController : ControllerBase
    {
        private readonly EstudianteService _service;

        public EstudianteController(EstudianteService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] EstudianteRequest request)
        {
            try
            {
                var mensaje = _service.Crear(request);
                return Ok(new { mensaje });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            try
            {
                var estudiantes = _service.ObtenerTodos();
                return Ok(estudiantes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            try
            {
                var estudiante = _service.ObtenerPorId(id);

                if (estudiante == null)
                    return NotFound(new { mensaje = "Estudiante no encontrado." });

                return Ok(estudiante);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
