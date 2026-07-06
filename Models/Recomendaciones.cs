using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace GuiasClinicasAPI.Models
{
    public class Recomendaciones
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int GuiaId { get; set; }

        [ForeignKey("GuiaId")]
        public GuiaClinica GuiaClinica { get; set; }

        [Required]
        [MaxLength(255)]
        public string Titulo { get; set; }

        [Required]
        public string Texto { get; set; }

        public string? Justificacion { get; set; }

        // Relación N:M con Hallazgos a través de Reglas
        public ICollection<Reglas> Reglas { get; set; } = new List<Reglas>();
    }
}
