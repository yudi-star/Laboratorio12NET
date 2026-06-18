using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio12NET.Controllers
{
    [ApiController]
    [Route("api/instructores")]
    public class InstructorController : ControllerBase
    {
        private readonly InstructorService _service;

        public InstructorController(InstructorService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] InstructorRequest request)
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
    }
}
