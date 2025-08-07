using Microsoft.AspNetCore.Mvc;
using VehiculoMvc = SeLoChaneo.Models.Vehiculo;
using SeLoChaneo.Services;

namespace SeLoChaneo.Controllers
{
    public class VehiculosWebController : Controller
    {
        private readonly VehiculoService _vehiculoService;

        public VehiculosWebController(VehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        // GET: /Vehiculos
        public async Task<IActionResult> Index()
        {
            var vehiculos = await _vehiculoService.ObtenerTodos();
            return View(vehiculos);
        }


        // GET: /Vehiculos/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: /Vehiculos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(VehiculoMvc vehiculo)
        {
            if (!ModelState.IsValid)
                return View(vehiculo);

            try
            {
                await _vehiculoService.Crear(vehiculo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vehiculo);
            }
        }

        // GET: /Vehiculos/Editar/{placa}
        [HttpGet]
        public async Task<IActionResult> Editar(string placa)
        {
            var vehiculo = await _vehiculoService.ObtenerPorPlaca(placa);
            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        // POST: /Vehiculos/Editar/{placa}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string placa, VehiculoMvc vehiculo)
        {
            if (placa != vehiculo.Placa)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(vehiculo);

            try
            {
                await _vehiculoService.Actualizar(placa, vehiculo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vehiculo);
            }
        }

        // GET: /Vehiculos/Eliminar/{placa}
        public async Task<IActionResult> Eliminar(string placa)
        {
            var vehiculo = await _vehiculoService.ObtenerPorPlaca(placa);
            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        // POST: /Vehiculos/Eliminar/{placa}
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(string placa)
        {
            await _vehiculoService.Eliminar(placa);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Vehiculos/Detalles/{placa}
        public async Task<IActionResult> Detalle(string placa)
        {
            var vehiculo = await _vehiculoService.ObtenerPorPlaca(placa);
            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }
    }
}




