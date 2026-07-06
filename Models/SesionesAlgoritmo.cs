using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class SesionesAlgoritmo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlgoritmoId { get; set; }

        [ForeignKey("AlgoritmoId")]
        public Algoritmos Algoritmo { get; set; }

        [Required]
        public int VersionId { get; set; }

        [ForeignKey("VersionId")]
        public VersionesAlgoritmo Version { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuarios Usuario { get; set; }

        [MaxLength(100)]
        public string? PacienteRef { get; set; }

        public int? NodoActualId { get; set; }

        [ForeignKey("NodoActualId")]
        public Nodos? NodoActual { get; set; }

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "en_progreso";

        public DateTime FechaInicio { get; set; } = DateTime.Now;

        public DateTime FechaUltimaActividad { get; set; } = DateTime.Now;

        public DateTime? FechaCompletado { get; set; }

        public string? ResultadoFinal { get; set; }

        public ICollection<RespuestasSesion> Respuestas { get; set; } = new List<RespuestasSesion>();

        public ICollection<ContextoEjecucion> Contexto { get; set; } = new List<ContextoEjecucion>();
    }
}
