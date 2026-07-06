using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class BloquesContenido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NodoId { get; set; }

        [ForeignKey("NodoId")]
        public Nodos Nodo { get; set; }

        [Required]
        [MaxLength(50)]
        public string Tipo { get; set; }

        [Required]
        public string Contenido { get; set; }

        public string? Condicion { get; set; }

        public int Orden { get; set; } = 1;

        [MaxLength(20)]
        public string? ColorFondo { get; set; }

        [MaxLength(50)]
        public string? Icono { get; set; }
    }
}
