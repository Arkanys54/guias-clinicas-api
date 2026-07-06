using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuiasClinicasAPI.Models
{
    public class CasosClinicos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categorias Categoria { get; set; }

        [Required]
        public int CreadoPorId { get; set; }

        [ForeignKey("CreadoPorId")]
        public Usuarios CreadoPor { get; set; }

        [Required]
        [MaxLength(255)]
        public string Titulo { get; set; }

        [MaxLength(255)]
        public string? Enfoque { get; set; }

        [Required]
        public string Premisa { get; set; }

        [Required]
        [MaxLength(500)]
        public string Pregunta { get; set; }

        // Imagen almacenada directamente en la base de datos
        public byte[]? ImagenDatos { get; set; }

        [MaxLength(50)]
        public string? ImagenTipo { get; set; }   // ej: "image/jpeg", "image/png"

        [MaxLength(20)]
        public string? Dificultad { get; set; }   // "Básico" | "Intermedio" | "Avanzado"

        // Guía clínica de referencia para este caso (opcional)
        public int? GuiaClinicaId { get; set; }

        [ForeignKey("GuiaClinicaId")]
        public GuiaClinica? GuiaClinica { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación 1:N con OpcionesRespuesta
        public ICollection<OpcionesRespuesta> Opciones { get; set; } = new List<OpcionesRespuesta>();

        // Relación 1:N con RespuestasUsuario
        public ICollection<RespuestasUsuario> Respuestas { get; set; } = new List<RespuestasUsuario>();
    }
}