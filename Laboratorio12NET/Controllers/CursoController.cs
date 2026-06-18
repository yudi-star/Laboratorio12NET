using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio12NET.Controllers
{
    [ApiController]
    [Route("api/cursos")]
    public class CursoController : ControllerBase
    {
        private readonly CursoService _service;

        public CursoController(CursoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CursoRequest request)
        {
            try
            {
                var mensaje = _service.Crear(request);

                if (mensaje != "Curso registrado correctamente.")
                    return BadRequest(new { mensaje });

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
                var cursos = _service.ObtenerTodos();
                return Ok(cursos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
