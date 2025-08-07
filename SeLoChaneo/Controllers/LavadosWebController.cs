using Microsoft.AspNetCore.Mvc;
using LavadoMvc = SeLoChaneo.Models.Lavado;
using SeLoChaneo.Services;

namespace SeLoChaneo.Controllers
{
    public class LavadosWebController : Controller
    {
        private readonly LavadoService _lavadoService;

        public LavadosWebController(LavadoService lavadoService)
        {
            _lavadoService = lavadoService;
        }

        // GET: /Lavados
        public async Task<IActionResult> Index()
        {
            var lavados = await _lavadoService.ObtenerTodos();
            return View(lavados);
        }

        // GET: /Lavados/Detalle/{id}
        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var lavado = await _lavadoService.ObtenerPorId(id);
            if (lavado == null)
                return NotFound();

            return View(lavado);
        }


        // GET: /Lavados/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: /Lavados/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(LavadoMvc lavado)
        {
            if (!ModelState.IsValid)
                return View(lavado);

            await _lavadoService.Crear(lavado);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Lavados/Editar/
        public async Task<IActionResult> Editar(int id)
        {
            var lavado = await _lavadoService.ObtenerPorId(id);
            if (lavado == null)
                return NotFound();

            return View(lavado);
        }

        // POST: /Lavados/Editar/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, LavadoMvc lavado)
        {
            if (id != lavado.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(lavado);

            await _lavadoService.Actualizar(id, lavado);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Lavados/Eliminar/
        public async Task<IActionResult> Eliminar(int id)
        {
            var lavado = await _lavadoService.ObtenerPorId(id);
            if (lavado == null)
                return NotFound();

            return View(lavado);
        }

        // POST: /Lavados/Eliminar/
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            await _lavadoService.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }

}


