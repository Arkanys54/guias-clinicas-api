namespace GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs
{
    // ── Entrada ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Se usa al crear/actualizar opciones junto con el caso clínico.
    /// </summary>
    public class OpcionRespuestaCreateDto
    {
        public string Letra { get; set; } = string.Empty;       // "A" | "B" | "C" | "D"
        public string Texto { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; } = false;
        public string? Justificacion { get; set; }              // Solo para la opción correcta
    }

    // ── Salida ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Vista completa — se usa en el panel Admin.
    /// Incluye justificación y marca cuál es la correcta.
    /// </summary>
    public class OpcionRespuestaDto
    {
        public int Id { get; set; }
        public string Letra { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; }
        public string? Justificacion { get; set; }
    }

    /// <summary>
    /// Vista restringida — se muestra al usuario antes de responder.
    /// No expone EsCorrecta ni Justificacion para no revelar la respuesta.
    /// </summary>
    public class OpcionRespuestaPublicaDto
    {
        public int Id { get; set; }
        public string Letra { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
    }

    /// <summary>
    /// Vista que se devuelve después de que el usuario respondió.
    /// Ya puede mostrar cuál era la correcta y la justificación.
    /// </summary>
    public class OpcionRespuestaResultadoDto
    {
        public int Id { get; set; }
        public string Letra { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; }
        public string? Justificacion { get; set; }
    }
}