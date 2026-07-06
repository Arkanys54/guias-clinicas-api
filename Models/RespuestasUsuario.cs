using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class RespuestasUsuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuarios Usuario { get; set; }

        [Required]
        public int CasoId { get; set; }

        [ForeignKey("CasoId")]
        public CasosClinicos Caso { get; set; }

        [Required]
        public int OpcionSeleccionadaId { get; set; }

        [ForeignKey("OpcionSeleccionadaId")]
        public OpcionesRespuesta OpcionSeleccionada { get; set; }

        public bool EsCorrecta { get; set; }

        public DateTime FechaRespuesta { get; set; } = DateTime.Now;
    }
}