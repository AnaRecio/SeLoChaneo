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
    public class EmpleadosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpleadosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Empleado>>> GetTodos()
        {
            var empleados = await _context.Empleados.ToListAsync();
            return Ok(empleados);
        }

        [HttpGet("{cedula}")]
        public async Task<ActionResult<Empleado>> GetPorCedula(string cedula)
        {
            var empleado = await _context.Empleados.FindAsync(cedula);
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }

        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Empleado empleado)
        {
            if (await _context.Empleados.AnyAsync(e => e.Cedula == empleado.Cedula))
                return Conflict("Ya existe un empleado con esta cédula.");

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPorCedula), new { cedula = empleado.Cedula }, empleado);
        }

        [HttpPut("{cedula}")]
        public async Task<ActionResult> Actualizar(string cedula, [FromBody] Empleado actualizado)
        {
            var empleado = await _context.Empleados.FindAsync(cedula);
            if (empleado == null) return NotFound();

            empleado.FechaNacimiento = actualizado.FechaNacimiento;
            empleado.FechaIngreso = actualizado.FechaIngreso;
            empleado.SalarioPorDia = actualizado.SalarioPorDia;
            empleado.DiasVacacionesAcumulados = actualizado.DiasVacacionesAcumulados;
            empleado.FechaRetiro = actualizado.FechaRetiro;
            empleado.MontoLiquidacion = actualizado.MontoLiquidacion;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{cedula}")]
        public async Task<ActionResult> Eliminar(string cedula)
        {
            var empleado = await _context.Empleados.FindAsync(cedula);
            if (empleado == null) return NotFound();

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}




