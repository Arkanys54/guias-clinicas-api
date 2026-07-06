using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class ReglasLogica
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NodoId { get; set; }

        [ForeignKey("NodoId")]
        public Nodos Nodo { get; set; }

        public int Prioridad { get; set; } = 1;

        [Required]
        public string Condicion { get; set; }

        [Required]
        public int NodoDestino { get; set; }

        [ForeignKey("NodoDestino")]
        public Nodos NodoDestinoNodo { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }
    }
}
