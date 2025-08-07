using SeLoChaneoAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SeLoChaneo.Services
{
    public interface ReporteService
    {
        Task<List<Reporte>> ObtenerTodos();
        Task<Reporte> ObtenerPorId(int id);
        Task Crear(Reporte reporte);
        Task Eliminar(int id);
    }
}

