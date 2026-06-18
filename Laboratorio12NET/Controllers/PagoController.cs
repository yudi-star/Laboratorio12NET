using Laboratorio12NET.Models.Request;
using Laboratorio12NET.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio12NET.Controllers
{
    [ApiController]
    [Route("api/pagos")]
    public class PagoController : ControllerBase
    {
        private readonly PagoService _service;

        public PagoController(PagoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] PagoRequest request)
        {
            try
            {
                var mensaje = _service.Crear(request);

                if (mensaje != "Pago registrado correctamente.")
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
