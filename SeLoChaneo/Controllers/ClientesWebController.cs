using Microsoft.AspNetCore.Mvc;
using ClienteMvc = SeLoChaneo.Models.Cliente;
using SeLoChaneo.Services;

namespace SeLoChaneo.Controllers
{
    public class ClientesWebController : Controller
    {
        private readonly ClienteService _clienteService;

        public ClientesWebController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerTodos();
            return View(clientes);
        }

        // GET: Clientes/Details
        public async Task<IActionResult> Detalle(string id)
        {
            var cliente = await _clienteService.ObtenerPorId(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // GET: Clientes/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Clientes/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ClienteMvc cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            try
            {
                await _clienteService.Crear(cliente);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Editar/{id}
        public async Task<IActionResult> Editar(string id)
        {
            var cliente = await _clienteService.ObtenerPorId(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(ClienteMvc cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            try
            {
                await _clienteService.Actualizar(cliente.Identificacion, cliente);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Eliminar/{id}
        public async Task<IActionResult> Eliminar(string id)
        {
            var cliente = await _clienteService.ObtenerPorId(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Eliminar/{id}
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            await _clienteService.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}




