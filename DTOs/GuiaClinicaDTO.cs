namespace GuiasClinicasAPI.DTOs
{
    // ── Entrada ──────────────────────────────────────────────────────────────

    public class GuiaClinicaCreateUpdateDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? EnlaceDocumento { get; set; }
        public string? NivelEvidencia { get; set; }
    }

    // ── Salida ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Resumen de guía — incluye cuántos casos clínicos tiene vinculados.
    /// </summary>
    public class GuiaClinicaResumenDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? EnlaceDocumento { get; set; }
        public string? NivelEvidencia { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public int TotalCasos { get; set; }
    }

    /// <summary>
    /// Detalle de guía con lista de casos vinculados (solo resumen de cada caso).
    /// </summary>
    public class GuiaClinicaDetalleDto : GuiaClinicaResumenDto
    {
        public List<CasoVinculadoDto> Casos { get; set; } = new();
    }

    /// <summary>
    /// Referencia mínima de un caso clínico para listar dentro de una guía.
    /// </summary>
    public class CasoVinculadoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string? Dificultad { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}