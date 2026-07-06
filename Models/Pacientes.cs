using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class Pacientes
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmpresaId { get; set; }

        [ForeignKey("EmpresaId")]
        public Empresas Empresa { get; set; }

        [Required]
        public int MedicoResponsableId { get; set; }

        [ForeignKey("MedicoResponsableId")]
        public Usuarios MedicoResponsable { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(255)]
        public string Apellido { get; set; }

        [Required]
        [MaxLength(50)]
        public string Documento { get; set; }

        [MaxLength(50)]
        public string? HistoriaClinica { get; set; }

        [MaxLength(20)]
        public string? Sexo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<EventosClinicos> EventosClinicos { get; set; } = new List<EventosClinicos>();

        public ICollection<AlertasClinicas> AlertasClinicas { get; set; } = new List<AlertasClinicas>();
    }
}

