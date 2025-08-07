using System.ComponentModel.DataAnnotations;

namespace SeLoChaneoAPI.Models
{
    public class Reporte
    {
        [Key]
        public int Id { get; set; }
        public string Contenido { get; set; } = string.Empty; 
        public DateTime Fecha { get; set; }
    }
}
