using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeLoChaneoAPI.Data;
using SeLoChaneoAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SeLoChaneoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LavadosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LavadosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Lavado>>> GetTodos()
        {
            return Ok(await _context.Lavados.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Lavado>> GetPorId(int id)
        {
            var lavado = await _context.Lavados.FindAsync(id);
            if (lavado == null) return NotFound();
            return Ok(lavado);
        }

        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Lavado lavado)
        {
            if (lavado.TipoLavado != "La joya")
                lavado.Precio = ObtenerPrecioFijo(lavado.TipoLavado);

            _context.Lavados.Add(lavado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPorId), new { id = lavado.Id }, lavado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Actualizar(int id, [FromBody] Lavado actualizado)
        {
            var lavado = await _context.Lavados.FindAsync(id);
            if (lavado == null) return NotFound();

            lavado.PlacaVehiculo = actualizado.PlacaVehiculo;
            lavado.IdCliente = actualizado.IdCliente;
            lavado.IdEmpleado = actualizado.IdEmpleado;
            lavado.TipoLavado = actualizado.TipoLavado;
            lavado.Estado = actualizado.Estado;

            if (lavado.TipoLavado != "La joya")
                lavado.Precio = ObtenerPrecioFijo(actualizado.TipoLavado);
            else
                lavado.Precio = actualizado.Precio;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var lavado = await _context.Lavados.FindAsync(id);
            if (lavado == null) return NotFound();

            _context.Lavados.Remove(lavado);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private decimal ObtenerPrecioFijo(string tipo)
        {
            return tipo switch
            {
                "Básico" => 8000,
                "Premium" => 12000,
                "Deluxe" => 20000,
                _ => 0
            };
        }
    }
}

