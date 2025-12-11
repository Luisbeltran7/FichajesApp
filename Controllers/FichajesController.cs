using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FichajesApp.Data;
using FichajesApp.Models;

namespace FichajesApp.Controllers
{
    public class FichajesController : Controller
    {
        private readonly FichajesDbContext _context;

        public FichajesController(FichajesDbContext context)
        {
            _context = context;
        }

        // GET: /Fichajes
        public async Task<IActionResult> Index()
        {
            var fichajes = await _context.Fichajes
                .Include(f => f.Empleado)
                .Include(f => f.TipoEventoJornada)
                .OrderByDescending(f => f.FechaHora)
                .ToListAsync();

            return View(fichajes);
        }

        // GET: /Fichajes/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Empleados = await _context.Empleados.ToListAsync();
            ViewBag.TiposEvento = await _context.TiposEventoJornada.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fichaje fichaje)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Empleados = await _context.Empleados.ToListAsync();
                ViewBag.TiposEvento = await _context.TiposEventoJornada.ToListAsync();
                return View(fichaje);
            }

            // Obtener código del tipo actual
            var tipoActual = await _context.TiposEventoJornada
                .Where(t => t.TipoEventoId == fichaje.TipoEventoId)
                .Select(t => t.Codigo)
                .FirstOrDefaultAsync();

            // Último fichaje del empleado
            var ultimo = await _context.Fichajes
                .Where(f => f.EmpleadoId == fichaje.EmpleadoId)
                .OrderByDescending(f => f.FechaHora)
                .FirstOrDefaultAsync();

            if (ultimo != null)
            {
                var codigoUltimo = await _context.TiposEventoJornada
                    .Where(t => t.TipoEventoId == ultimo.TipoEventoId)
                    .Select(t => t.Codigo)
                    .FirstOrDefaultAsync();

                // Validar transición según el último evento
                bool transicionValida = codigoUltimo switch
                {
                    "ENTRADA" => tipoActual == "INICIO_PAUSA" || tipoActual == "SALIDA",
                    "INICIO_PAUSA" => tipoActual == "FIN_PAUSA",
                    "FIN_PAUSA" => tipoActual == "SALIDA" || tipoActual == "INICIO_PAUSA",
                    "SALIDA" => tipoActual == "ENTRADA",
                    _ => true
                };

                if (!transicionValida)
                {
                    ModelState.AddModelError(string.Empty,
                        $"Transición no válida: después de {codigoUltimo} no se permite {tipoActual}.");
                    ViewBag.Empleados = await _context.Empleados.ToListAsync();
                    ViewBag.TiposEvento = await _context.TiposEventoJornada.ToListAsync();
                    return View(fichaje);
                }
            }

            fichaje.FechaHora = DateTime.Now;
            _context.Fichajes.Add(fichaje);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> InformeDiario(int? empleadoId, DateTime? fecha)
        {
            var empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
            ViewBag.Empleados = empleados;

            var dia = (fecha ?? DateTime.Today).Date;
            var empleadoSeleccionado = empleadoId ?? empleados.FirstOrDefault()?.EmpleadoId;

            if (empleadoSeleccionado == null)
            {
                return View(new InformeDiarioViewModel()); // sin datos si no hay empleados
            }

            var fichajesDia = await _context.Fichajes
                .Include(f => f.TipoEventoJornada)
                .Where(f => f.EmpleadoId == empleadoSeleccionado
                            && f.FechaHora.Date == dia)
                .OrderBy(f => f.FechaHora)
                .ToListAsync();

            DateTime? primeraEntrada = fichajesDia
                .Where(f => f.TipoEventoJornada.Codigo == "ENTRADA")
                .Select(f => (DateTime?)f.FechaHora)
                .FirstOrDefault();

            DateTime? ultimaSalida = fichajesDia
                .Where(f => f.TipoEventoJornada.Codigo == "SALIDA")
                .Select(f => (DateTime?)f.FechaHora)
                .LastOrDefault();

            // Calcular pares INICIO_PAUSA–FIN_PAUSA
            var pausas = new List<(DateTime inicio, DateTime fin)>();
            DateTime? inicioPausaActual = null;

            foreach (var f in fichajesDia)
            {
                var cod = f.TipoEventoJornada.Codigo;
                if (cod == "INICIO_PAUSA")
                {
                    inicioPausaActual = f.FechaHora;
                }
                else if (cod == "FIN_PAUSA" && inicioPausaActual.HasValue)
                {
                    pausas.Add((inicioPausaActual.Value, f.FechaHora));
                    inicioPausaActual = null;
                }
            }

            var tiempoPausa = TimeSpan.FromMinutes(
                pausas.Sum(p => (p.fin - p.inicio).TotalMinutes));

            TimeSpan totalJornada = TimeSpan.Zero;
            if (primeraEntrada.HasValue && ultimaSalida.HasValue && ultimaSalida >= primeraEntrada)
                totalJornada = ultimaSalida.Value - primeraEntrada.Value;
            else
                totalJornada = TimeSpan.Zero;


            var empleado = empleados.First(e => e.EmpleadoId == empleadoSeleccionado);

            var vm = new InformeDiarioViewModel
            {
                EmpleadoId = empleado.EmpleadoId,
                NombreCompleto = $"{empleado.Nombre} {empleado.Apellidos}",
                Fecha = dia,
                PrimeraEntrada = primeraEntrada,
                UltimaSalida = ultimaSalida,
                TiempoPausa = tiempoPausa,
                TiempoTrabajo = totalJornada
            };

            return View(vm);
        }


    }
}
