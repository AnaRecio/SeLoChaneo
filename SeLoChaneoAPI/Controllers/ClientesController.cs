using Microsoft.AspNetCore.Mvc;
using SeLoChaneoAPI.Models;
using SeLoChaneoAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SeLoChaneoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> GetTodos()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetPorId(string id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Cliente cliente)
        {
            if (await _context.Clientes.AnyAsync(c => c.Identificacion == cliente.Identificacion))
                return Conflict("Ya existe un cliente con esta identificación.");

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPorId), new { id = cliente.Identificacion }, cliente);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Actualizar(string id, [FromBody] Cliente actualizado)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            cliente.NombreCompleto = actualizado.NombreCompleto;
            cliente.Provincia = actualizado.Provincia;
            cliente.Canton = actualizado.Canton;
            cliente.Distrito = actualizado.Distrito;
            cliente.DireccionExacta = actualizado.DireccionExacta;
            cliente.Telefono = actualizado.Telefono;
            cliente.PreferenciaLavado = actualizado.PreferenciaLavado;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(string id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}




