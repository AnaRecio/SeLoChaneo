using Microsoft.AspNetCore.Mvc;
using EmpleadoMvc = SeLoChaneo.Models.Empleado;
using SeLoChaneo.Services;

namespace SeLoChaneo.Controllers
{
    public class EmpleadosWebController : Controller
    {
        private readonly EmpleadoService _empleadoService;

        public EmpleadosWebController(EmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        public async Task<IActionResult> Index()
        {
            var empleados = await _empleadoService.ObtenerTodos();
            return View(empleados);
        }

        // GET: Empleados/Detalle/{cedula}
        [HttpGet]
        public async Task<IActionResult> Detalle(string cedula)
        {
            var empleado = await _empleadoService.ObtenerPorCedula(cedula);
            if (empleado == null)
                return NotFound();

            return View(empleado);
        }


        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(EmpleadoMvc empleado)
        {
            if (!ModelState.IsValid) return View(empleado);

            await _empleadoService.Crear(empleado);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string cedula)
        {
            var empleado = await _empleadoService.ObtenerPorCedula(cedula);
            if (empleado == null) return NotFound();

            return View(empleado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string cedula, EmpleadoMvc empleado)
        {
            if (!ModelState.IsValid) return View(empleado);

            await _empleadoService.Actualizar(cedula, empleado);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(string cedula)
        {
            var empleado = await _empleadoService.ObtenerPorCedula(cedula);
            if (empleado == null) return NotFound();

            return View(empleado);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(string cedula)
        {
            await _empleadoService.Eliminar(cedula);
            return RedirectToAction(nameof(Index));
        }
    }
}




