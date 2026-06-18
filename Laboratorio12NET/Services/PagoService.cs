using Laboratorio12NET.Domain;
using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Models.Request;

namespace Laboratorio12NET.Services
{
    public class PagoService
    {
        private readonly AppDbContext _context;

        public PagoService(AppDbContext context)
        {
            _context = context;
        }

        public string Crear(PagoRequest request)
        {
            if (request.Monto <= 0)
                return "El monto del pago debe ser mayor a cero.";

            var matriculaExiste = _context.Matriculas
                .Any(m => m.IdMatricula == request.IdMatricula);

            if (!matriculaExiste)
                return "La matrícula especificada no existe.";

            var pago = new Pago
            {
                IdMatricula = request.IdMatricula,
                Monto = request.Monto,
                FechaPago = DateTime.Now,
                MetodoPago = request.MetodoPago,
                EstadoPago = request.EstadoPago
            };

            _context.Pagos.Add(pago);
            _context.SaveChanges();
            return "Pago registrado correctamente.";
        }
    }
}
