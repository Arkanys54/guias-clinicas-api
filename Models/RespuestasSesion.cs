using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class RespuestasSesion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SesionId { get; set; }

        [ForeignKey("SesionId")]
        public SesionesAlgoritmo Sesion { get; set; }

        [Required]
        public int NodoId { get; set; }

        [ForeignKey("NodoId")]
        public Nodos Nodo { get; set; }

        [Required]
        public string Respuesta { get; set; }

        public DateTime FechaRespuesta { get; set; } = DateTime.Now;

        public int NumeroIntento { get; set; } = 1;

        public bool Invalidada { get; set; } = false;

        public int? PuntosAsignados { get; set; }
    }
}
