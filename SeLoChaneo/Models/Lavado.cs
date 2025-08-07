using System;
using System.ComponentModel.DataAnnotations;

namespace SeLoChaneo.Models
{
    public class Lavado
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PlacaVehiculo { get; set; }
        public string IdCliente { get; set; }
        public string IdEmpleado { get; set; }
        public string TipoLavado { get; set; }
        public decimal Precio { get; set; }
        public decimal IVA => Precio * 0.13m;
        public decimal Total => Precio + IVA;
        public string Estado { get; set; }
    }
}
