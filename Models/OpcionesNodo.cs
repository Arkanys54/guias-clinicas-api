using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class OpcionesNodo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NodoId { get; set; }

        [ForeignKey("NodoId")]
        public Nodos Nodo { get; set; }

        [Required]
        [MaxLength(255)]
        public string Etiqueta { get; set; }

        [Required]
        [MaxLength(100)]
        public string Valor { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [MaxLength(50)]
        public string? Icono { get; set; }

        [MaxLength(20)]
        public string? Color { get; set; }

        public int Orden { get; set; } = 1;

        public int? PuntosAsignados { get; set; }

        public ICollection<Transiciones> Transiciones { get; set; } = new List<Transiciones>();
    }
}
