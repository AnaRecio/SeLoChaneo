using System;
using System.ComponentModel.DataAnnotations;

namespace SeLoChaneo.Models
{
    public class Vehiculo
    {
        [Key]
        [Required]
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Traccion { get; set; }
        public string Color { get; set; }
        public DateTime UltimaFechaAtencion { get; set; }
        public bool TratamientoNanoCeramico { get; set; }
    }
}
