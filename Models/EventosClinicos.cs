using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class EventosClinicos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [ForeignKey("PacienteId")]
        public Pacientes Paciente { get; set; }

        [Required]
        public int MedicoId { get; set; }

        [ForeignKey("MedicoId")]
        public Usuarios Medico { get; set; }

        public int? CreadoPorId { get; set; }

        [ForeignKey("CreadoPorId")]
        public Usuarios? CreadoPor { get; set; }

        [Required]
        [MaxLength(100)]
        public string TipoEvento { get; set; }

        [MaxLength(100)]
        public string? Subtipo { get; set; }

        [Required]
        [MaxLength(500)]
        public string ValorPrincipal { get; set; }

        [MaxLength(50)]
        public string? Unidad { get; set; }

        [MaxLength(50)]
        public string Origen { get; set; } = "simulado";

        [MaxLength(30)]
        public string Estado { get; set; } = "recibido";

        public bool EsCritico { get; set; } = false;

        public DateTime FechaEvento { get; set; } = DateTime.Now;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Procesado { get; set; } = false;

        public string? PayloadJson { get; set; }

        public string? Observaciones { get; set; }

        public ICollection<AlertasClinicas> AlertasClinicas { get; set; } = new List<AlertasClinicas>();
    }
}

