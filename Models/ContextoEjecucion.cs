using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class ContextoEjecucion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SesionId { get; set; }

        [ForeignKey("SesionId")]
        public SesionesAlgoritmo Sesion { get; set; }

        public int? NodoComputedId { get; set; }

        [ForeignKey("NodoComputedId")]
        public Nodos? NodoComputed { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreVariable { get; set; }

        [Required]
        public string Valor { get; set; }

        public DateTime FechaCalculo { get; set; } = DateTime.Now;
    }
}
