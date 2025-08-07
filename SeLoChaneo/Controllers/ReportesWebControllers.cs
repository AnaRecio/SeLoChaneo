using Microsoft.AspNetCore.Mvc;
using ReporteMvc = SeLoChaneo.Models.Reporte;
using SeLoChaneo.Services;
using System.Threading.Tasks;

namespace SeLoChaneo.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        // GET: /Reportes/
        public async Task<IActionResult> Index()
        {
            var reportes = await _reporteService.ObtenerTodos();
            return View(reportes);
        }

        // GET: /Reportes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var reporte = await _reporteService.ObtenerPorId(id);
            if (reporte == null)
                return NotFound();

            return View(reporte);
        }

        // GET: /Reportes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Reportes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReporteMvc reporte)
        {
            if (ModelState.IsValid)
            {
                await _reporteService.Crear(reporte);
                return RedirectToAction(nameof(Index));
            }

            return View(reporte);
        }

        // GET: /Reportes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var reporte = await _reporteService.ObtenerPorId(id);
            if (reporte == null)
                return NotFound();

            return View(reporte);
        }

        // POST: /Reportes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _reporteService.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
