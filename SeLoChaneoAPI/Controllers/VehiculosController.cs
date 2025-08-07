using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeLoChaneoAPI.Models;
using SeLoChaneoAPI.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SeLoChaneoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Vehiculo>>> GetTodos()
        {
            return Ok(await _context.Vehiculos.ToListAsync());
        }

        [HttpGet("{placa}")]
        public async Task<ActionResult<Vehiculo>> GetPorPlaca(string placa)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(placa);
            if (vehiculo == null) return NotFound();
            return Ok(vehiculo);
        }

        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Vehiculo vehiculo)
        {
            if (await _context.Vehiculos.AnyAsync(v => v.Placa == vehiculo.Placa))
                return Conflict("Ya existe un vehículo con esta placa.");

            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPorPlaca), new { placa = vehiculo.Placa }, vehiculo);
        }

        [HttpPut("{placa}")]
        public async Task<ActionResult> Actualizar(string placa, [FromBody] Vehiculo actualizado)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(placa);
            if (vehiculo == null) return NotFound();

            vehiculo.Marca = actualizado.Marca;
            vehiculo.Modelo = actualizado.Modelo;
            vehiculo.Traccion = actualizado.Traccion;
            vehiculo.Color = actualizado.Color;
            vehiculo.UltimaFechaAtencion = actualizado.UltimaFechaAtencion;
            vehiculo.TratamientoNanoCeramico = actualizado.TratamientoNanoCeramico;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{placa}")]
        public async Task<ActionResult> Eliminar(string placa)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(placa);
            if (vehiculo == null) return NotFound();

            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}


