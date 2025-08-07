using System.ComponentModel.DataAnnotations;

namespace SeLoChaneoAPI.Models
{
    public class Empleado
    {
        [Key]
        public string Cedula { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal SalarioPorDia { get; set; }
        public int DiasVacacionesAcumulados { get; set; }
        public DateTime? FechaRetiro { get; set; }
        public decimal? MontoLiquidacion { get; set; }
    }
}

