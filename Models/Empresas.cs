using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace GuiasClinicasAPI.Models
{
    // Modelo para empresas
    public class Empresas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }

        [MaxLength(50)]
        public string? NIT { get; set; }

        [MaxLength(500)]
        public string? Direccion { get; set; }

        [MaxLength(50)]
        public string? Telefono { get; set; }

        [MaxLength(255)]
        public string? Email { get; set; }

        public bool Activa { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relación 1:N con Usuarios
        public ICollection<Usuarios> Usuarios { get; set; } = new List<Usuarios>();
    }
}