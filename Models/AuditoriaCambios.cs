using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class AuditoriaCambios
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoEntidad { get; set; }

        [Required]
        public int EntidadId { get; set; }

        public int? VersionId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Accion { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuarios Usuario { get; set; }

        public DateTime FechaAccion { get; set; } = DateTime.Now;

        public string? DatosAntes { get; set; }

        public string? DatosDespues { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }
    }
}
