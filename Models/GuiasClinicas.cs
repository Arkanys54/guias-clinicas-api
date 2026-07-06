using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace GuiasClinicasAPI.Models
{
    // 1. Modelo para guias_clinicas
    public class GuiaClinica
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Titulo { get; set; }

        public string? Descripcion { get; set; }

        public string? EnlaceDocumento { get; set; }

        [MaxLength(20)]
        public string? NivelEvidencia { get; set; }

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Relación 1:N con Recomendaciones
        public ICollection<Recomendaciones> Recomendaciones { get; set; } = new List<Recomendaciones>();

        // Relación 1:N con CasosClinicos
        public ICollection<CasosClinicos> CasosClinicos { get; set; } = new List<CasosClinicos>();
    }
}