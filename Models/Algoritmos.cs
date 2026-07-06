using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class Algoritmos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categorias Categoria { get; set; }

        [Required]
        public int CreadoPorId { get; set; }

        [ForeignKey("CreadoPorId")]
        public Usuarios CreadoPor { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        [MaxLength(50)]
        public string? Icono { get; set; }

        public string? EvidenciaRef { get; set; }

        public ICollection<VersionesAlgoritmo> Versiones { get; set; } = new List<VersionesAlgoritmo>();

        public ICollection<SesionesAlgoritmo> Sesiones { get; set; } = new List<SesionesAlgoritmo>();
    }
}
