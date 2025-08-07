using System.ComponentModel.DataAnnotations;

namespace SeLoChaneoAPI.Models
{
    public class Vehiculo
    {
        [Key]
        public string Placa { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Traccion { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public DateTime UltimaFechaAtencion { get; set; }
        public bool TratamientoNanoCeramico { get; set; }

        public Vehiculo()
        {
            Color = string.Empty;
        }
    }
}

