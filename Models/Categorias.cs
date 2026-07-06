using System.ComponentModel.DataAnnotations;

namespace GuiasClinicasAPI.Models
{
    public class Categorias
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [MaxLength(10)]
        public string? Icono { get; set; }

        public bool Activa { get; set; } = true;

        // Relación 1:N con CasosClinicos
        public ICollection<CasosClinicos> CasosClinicos { get; set; } = new List<CasosClinicos>();
    }
}