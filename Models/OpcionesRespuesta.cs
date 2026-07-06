using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class OpcionesRespuesta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CasoId { get; set; }

        [ForeignKey("CasoId")]
        public CasosClinicos Caso { get; set; }

        [Required]
        [MaxLength(1)]
        public string Letra { get; set; }   // "A" | "B" | "C" | "D"

        [Required]
        [MaxLength(500)]
        public string Texto { get; set; }

        public bool EsCorrecta { get; set; } = false;

        // Solo se llena en la opción correcta
        public string? Justificacion { get; set; }

        // Relación 1:N con RespuestasUsuario
        public ICollection<RespuestasUsuario> Respuestas { get; set; } = new List<RespuestasUsuario>();
    }
}