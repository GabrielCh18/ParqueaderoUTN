using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParqueaderoUTN.Data;
using ParqueaderoUTN.Models;
using ParqueaderoUTN.Services;
using System.Numerics;

namespace ParqueaderoUTN.Controllers
{
    public class ParqueaderoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CalculadoraTarifa _calculadora;

        public ParqueaderoController(ApplicationDbContext context, CalculadoraTarifa calculadora)
        {
            _context = context;
            _calculadora = calculadora;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Buscar en la base de datos todos los vehículos que siguen en el parqueadero 
            var vehiculosDentro = await _context.RegistrosParqueo
                .Where(r => r.FechaSalida == null)
                .OrderByDescending(r => r.FechaIngreso)
                .ToListAsync();

            return View(vehiculosDentro);
        }

        // REGISTRAR INGRESO
        [HttpPost]
        public async Task<IActionResult> RegistrarIngreso(string placa, string tipoTarifa, string observaciones)
        {
            //Buscar si el vehículo ya está parqueado
            var vehiculoYaEstaAdentro = await _context.RegistrosParqueo
                .FirstOrDefaultAsync(r => r.Placa == placa && r.FechaSalida == null);

            if (vehiculoYaEstaAdentro != null)
            {
                // Si lo encuentra, enviamos un mensaje de error a la vista y cancelamos el registro
                TempData["Error"] = $"El vehículo con placa {placa} ya se encuentra dentro del parqueadero.";
                return RedirectToAction("Index");
            }

            // Si no está adentro, procedemos a registrarlo normalmente
            var nuevoIngreso = new RegistroParqueo
            {
                Placa = placa,
                TipoTarifa = tipoTarifa, // VIP o Estándar 
                FechaIngreso = DateTime.Now,
                Observaciones = observaciones,
                UsuarioOperador = "Admin" 
            };

            _context.RegistrosParqueo.Add(nuevoIngreso);
            await _context.SaveChangesAsync();

            // Mensaje de éxito
            TempData["Exito"] = "Vehículo ingresado correctamente.";

            return RedirectToAction("Index");
        }

        // REGISTRAR SALIDA Y CALCULAR PAGO 
        [HttpPost]
        public async Task<IActionResult> RegistrarSalida(string placa, string metodoPago)
        {
           // Buscar el vehículo que no ha salido aún 
            var registro = await _context.RegistrosParqueo
                .FirstOrDefaultAsync(r => r.Placa == placa && r.FechaSalida == null);

            if (registro == null) return NotFound("Vehículo no encontrado en el parqueadero.");

            registro.FechaSalida = DateTime.Now; 

            // Calcular tiempo (redondeando hacia arriba la hora iniciada)
            var diferencia = registro.FechaSalida.Value - registro.FechaIngreso;
            int horas = (int)Math.Ceiling(diferencia.TotalHours);
            if (horas == 0) horas = 1; // Mínimo 1 hora

            registro.HorasCalculadas = horas; 

            // Aplicar Regla: > 5 horas es tarifa diaria
            registro.MontoCobrado = _calculadora.CalcularMonto(horas, registro.TipoTarifa);
            registro.MetodoPago = metodoPago; 

            await _context.SaveChangesAsync();  
            return View("TicketSalida", registro);
        }

        // CONSULTAR HISTORIAL Y REPORTE DE RECAUDACIÓN
        public async Task<IActionResult> Historial(string buscarPlaca, DateTime? fechaInicio, DateTime? fechaFin)
        {
            // Empezamos buscando solo los vehículos que ya salieron
            var query = _context.RegistrosParqueo.Where(r => r.FechaSalida != null).AsQueryable();

            // Filtro 1: Por Placa
            if (!string.IsNullOrEmpty(buscarPlaca))
            {
                query = query.Where(r => r.Placa.Contains(buscarPlaca));
            }

            // Filtro 2: Por rango de fechas (Fecha de Salida)
            if (fechaInicio.HasValue)
            {
                query = query.Where(r => r.FechaSalida >= fechaInicio.Value);
            }
            if (fechaFin.HasValue)
            {
                // Sumamos un día para incluir hasta el último minuto del día final
                query = query.Where(r => r.FechaSalida <= fechaFin.Value.AddDays(1));
            }

            // Ejecutamos la consulta a la Base de Datos
            var historial = await query.OrderByDescending(r => r.FechaSalida).ToListAsync();

            // Calculamos el Total Recaudado para el Reporte
            ViewBag.TotalRecaudado = historial.Sum(r => r.MontoCobrado ?? 0);
            ViewBag.PlacaFiltro = buscarPlaca;
            ViewBag.InicioFiltro = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FinFiltro = fechaFin?.ToString("yyyy-MM-dd");

            return View(historial);
        }
    }
}
