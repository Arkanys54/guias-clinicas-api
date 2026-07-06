using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GuiasClinicasAPI.Models
{ 
    public class Hallazgos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        // Relación N:M con Recomendaciones a través de Reglas
        public ICollection<Reglas> Reglas { get; set; } = new List<Reglas>();
    }
    
}
