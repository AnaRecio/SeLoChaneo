using System.ComponentModel.DataAnnotations;

namespace SeLoChaneo.Models
{
    public class Cliente
    {
        [Key]
        [Required]
        public string Identificacion { get; set; }

        [Required]
        public string NombreCompleto { get; set; }

        public string Provincia { get; set; }
        public string Canton { get; set; }
        public string Distrito { get; set; }
        public string DireccionExacta { get; set; }

        [Phone]
        public string Telefono { get; set; }

        public string PreferenciaLavado { get; set; }
    }
}


