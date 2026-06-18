using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio12NET.Controllers
{
    [ApiController]
    [Route("api/matriculas")]
    public class MatriculaController : ControllerBase
    {
        private readonly MatriculaService _service;

        public MatriculaController(MatriculaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] MatriculaRequest request)
        {
            try
            {
                var mensaje = _service.Crear(request);

                if (mensaje != "Matrícula registrada correctamente.")
                    return BadRequest(new { mensaje });

                return Ok(new { mensaje });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
