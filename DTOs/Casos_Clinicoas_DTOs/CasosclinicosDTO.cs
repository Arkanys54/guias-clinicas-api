namespace GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs
{
    // ── Entrada ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Payload para crear un caso clínico completo desde el panel Admin.
    /// La imagen se envía como Base64 en el campo ImagenBase64.
    /// </summary>
    public class CasoClinicoCreateDto
    {
        public int CategoriaId { get; set; }

        // Guía clínica de referencia (opcional)
        public int? GuiaClinicaId { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string Premisa { get; set; } = string.Empty;
        public string Pregunta { get; set; } = string.Empty;

        // Imagen opcional — se convierte a byte[] en el controlador
        public string? ImagenBase64 { get; set; }
        public string? ImagenTipo { get; set; }     // "image/jpeg" | "image/png"

        public string? Dificultad { get; set; }     // "Básico" | "Intermedio" | "Avanzado"

        // Mínimo 2 opciones, máximo 4; exactamente una debe tener EsCorrecta = true
        public List<OpcionRespuestaCreateDto> Opciones { get; set; } = new();
    }

    /// <summary>
    /// Payload para actualizar un caso existente.
    /// Incluye todas las opciones de respuesta; se reemplazan por completo.
    /// </summary>
    public class CasoClinicoUpdateDto
    {
        public int CategoriaId { get; set; }

        // Guía clínica de referencia (opcional; null = desvincula)
        public int? GuiaClinicaId { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string Premisa { get; set; } = string.Empty;
        public string Pregunta { get; set; } = string.Empty;
        public string? ImagenBase64 { get; set; }
        public string? ImagenTipo { get; set; }
        public string? Dificultad { get; set; }
        public bool Activo { get; set; }
        public List<OpcionRespuestaCreateDto> Opciones { get; set; } = new();
    }

    // ── Salida ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Tarjeta de listado — sin imagen ni opciones para no pesar en la red.
    /// </summary>
    public class CasoClinicoResumenDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string? Dificultad { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public bool TieneImagen { get; set; }
        public int TotalRespuestas { get; set; }

        // Guía clínica vinculada (null si no tiene)
        public int? GuiaClinicaId { get; set; }
        public string? GuiaClinicaTitulo { get; set; }
    }

    /// <summary>
    /// Detalle completo para el panel Admin.
    /// Incluye opciones con EsCorrecta y Justificacion.
    /// </summary>
    public class CasoClinicoAdminDto
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public int? GuiaClinicaId { get; set; }
        public string? GuiaClinicaTitulo { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string Premisa { get; set; } = string.Empty;
        public string Pregunta { get; set; } = string.Empty;
        public string? ImagenBase64 { get; set; }
        public string? ImagenTipo { get; set; }
        public string? Dificultad { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPorNombre { get; set; } = string.Empty;
        public List<OpcionRespuestaDto> Opciones { get; set; } = new();
    }

    /// <summary>
    /// Detalle para el usuario: muestra premisa, pregunta e imagen,
    /// pero las opciones van sin EsCorrecta ni Justificacion.
    /// </summary>
    public class CasoClinicoUsuarioDto
    {
        public int Id { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public int? GuiaClinicaId { get; set; }
        public string? GuiaClinicaTitulo { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Enfoque { get; set; }
        public string Premisa { get; set; } = string.Empty;
        public string Pregunta { get; set; } = string.Empty;
        public string? ImagenBase64 { get; set; }
        public string? ImagenTipo { get; set; }
        public string? Dificultad { get; set; }
        public List<OpcionRespuestaPublicaDto> Opciones { get; set; } = new();
    }
}