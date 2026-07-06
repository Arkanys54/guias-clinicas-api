using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class AlertasClinicas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventoClinicoId { get; set; }

        [ForeignKey("EventoClinicoId")]
        public EventosClinicos EventoClinico { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [ForeignKey("PacienteId")]
        public Pacientes Paciente { get; set; }

        [Required]
        public int MedicoId { get; set; }

        [ForeignKey("MedicoId")]
        public Usuarios Medico { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoAlerta { get; set; }

        [Required]
        [MaxLength(255)]
        public string Titulo { get; set; }

        [Required]
        public string Mensaje { get; set; }

        [MaxLength(20)]
        public string Nivel { get; set; } = "media";

        public bool Leida { get; set; } = false;

        public bool Resuelta { get; set; } = false;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaLectura { get; set; }

        public DateTime? FechaResolucion { get; set; }

        public string? ResumenRecomendaciones { get; set; }

        [MaxLength(100)]
        public string? HallazgoClave { get; set; }

        public int? AlgoritmoSugeridoId { get; set; }

        [ForeignKey("AlgoritmoSugeridoId")]
        public Algoritmos? AlgoritmoSugerido { get; set; }

        public string? DatosAccionJson { get; set; }
    }
}

