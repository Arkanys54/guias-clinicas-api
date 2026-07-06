using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class VersionesAlgoritmo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlgoritmoId { get; set; }

        [ForeignKey("AlgoritmoId")]
        public Algoritmos Algoritmo { get; set; }

        public int NumeroVersion { get; set; } = 1;

        [Required]
        [MaxLength(50)]
        public string Estado { get; set; } = "borrador";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaEstado { get; set; } = DateTime.Now;

        public int? PublicadoPorId { get; set; }

        [ForeignKey("PublicadoPorId")]
        public Usuarios? PublicadoPor { get; set; }

        public string? NotasCambio { get; set; }

        public bool ValidacionCompleta { get; set; } = false;

        public string? ErroresValidacion { get; set; }

        public ICollection<Nodos> Nodos { get; set; } = new List<Nodos>();

        public ICollection<SesionesAlgoritmo> Sesiones { get; set; } = new List<SesionesAlgoritmo>();

        public ICollection<ValidacionesVersion> Validaciones { get; set; } = new List<ValidacionesVersion>();
    }
}
