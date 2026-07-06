using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class Nodos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VersionId { get; set; }

        [ForeignKey("VersionId")]
        public VersionesAlgoritmo Version { get; set; }

        [Required]
        [MaxLength(50)]
        public string Tipo { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        [Required]
        public string Contenido { get; set; }

        public bool EsInicio { get; set; } = false;

        public bool EsTerminal { get; set; } = false;

        public int? OrdenVisual { get; set; }

        public int? PosicionX { get; set; }

        public int? PosicionY { get; set; }

        [MaxLength(50)]
        public string? Icono { get; set; }

        [MaxLength(20)]
        public string? Color { get; set; }

        public ICollection<OpcionesNodo> Opciones { get; set; } = new List<OpcionesNodo>();

        public ICollection<Transiciones> TransicionesOrigen { get; set; } = new List<Transiciones>();

        public ICollection<Transiciones> TransicionesDestino { get; set; } = new List<Transiciones>();

        public ICollection<BloquesContenido> BloquesContenido { get; set; } = new List<BloquesContenido>();

        public ICollection<ReglasLogica> Reglas { get; set; } = new List<ReglasLogica>();

        public ICollection<ReglasLogica> ReglaComoDestino { get; set; } = new List<ReglasLogica>();

        public ICollection<SesionesAlgoritmo> SesionesActuales { get; set; } = new List<SesionesAlgoritmo>();

        public ICollection<RespuestasSesion> RespuestasSesion { get; set; } = new List<RespuestasSesion>();

        public ICollection<ContextoEjecucion> ContextosCalculados { get; set; } = new List<ContextoEjecucion>();
    }
}
