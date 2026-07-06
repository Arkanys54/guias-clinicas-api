using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class DispositivosPush
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuarios Usuario { get; set; }

        [Required]
        [MaxLength(500)]
        public string Token { get; set; }

        [Required]
        [MaxLength(30)]
        public string Plataforma { get; set; } = "android";

        [Required]
        [MaxLength(30)]
        public string Proveedor { get; set; } = "expo";

        [MaxLength(255)]
        public string? DispositivoId { get; set; }

        [MaxLength(150)]
        public string? NombreDispositivo { get; set; }

        [MaxLength(120)]
        public string? Modelo { get; set; }

        [MaxLength(80)]
        public string? SistemaOperativo { get; set; }

        [MaxLength(40)]
        public string? AppVersion { get; set; }

        [MaxLength(20)]
        public string Ambiente { get; set; } = "production";

        public bool PermisosOtorgados { get; set; } = true;

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime UltimoRegistro { get; set; } = DateTime.Now;

        public DateTime? UltimoEnvioExitoso { get; set; }

        [MaxLength(500)]
        public string? UltimoError { get; set; }

        [MaxLength(200)]
        public string? UltimoTicketId { get; set; }
    }
}
