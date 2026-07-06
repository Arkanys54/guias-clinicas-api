using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class ValidacionesVersion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VersionId { get; set; }

        [ForeignKey("VersionId")]
        public VersionesAlgoritmo Version { get; set; }

        public DateTime FechaValidacion { get; set; } = DateTime.Now;

        public bool EsValida { get; set; }

        public string? Errores { get; set; }

        public string? Advertencias { get; set; }
    }
}
