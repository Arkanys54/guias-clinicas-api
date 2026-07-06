namespace GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs
{
    // ── Entrada ──────────────────────────────────────────────────────────────

    public class CategoriaCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Icono { get; set; }
    }

    public class CategoriaUpdateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Icono { get; set; }
        public bool Activa { get; set; }
    }

    // ── Salida ───────────────────────────────────────────────────────────────

    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Icono { get; set; }
        public bool Activa { get; set; }
        public int TotalCasos { get; set; }        // Cuántos casos tiene la categoría
    }
}