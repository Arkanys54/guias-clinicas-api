using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static GuiasClinicasAPI.Models.Hallazgos;

namespace GuiasClinicasAPI.Models
{
    public class Reglas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HallazgoId { get; set; }

        [ForeignKey("HallazgoId")]
        public Hallazgos Hallazgo { get; set; }

        [Required]
        public int RecomendacionId { get; set; }

        [ForeignKey("RecomendacionId")]
        public Recomendaciones Recomendacion { get; set; }

        public int Prioridad { get; set; } = 1;
    }
}
