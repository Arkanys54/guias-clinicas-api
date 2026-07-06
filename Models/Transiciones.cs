using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class Transiciones
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NodoOrigen { get; set; }

        [ForeignKey("NodoOrigen")]
        public Nodos NodoOrigenNodo { get; set; }

        [Required]
        public int NodoDestino { get; set; }

        [ForeignKey("NodoDestino")]
        public Nodos NodoDestinoNodo { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoTransicion { get; set; } = "simple";

        public int? OpcionId { get; set; }

        [ForeignKey("OpcionId")]
        public OpcionesNodo? Opcion { get; set; }

        public string? Condicion { get; set; }

        public int Prioridad { get; set; } = 1;

        [MaxLength(500)]
        public string? Descripcion { get; set; }
    }
}
