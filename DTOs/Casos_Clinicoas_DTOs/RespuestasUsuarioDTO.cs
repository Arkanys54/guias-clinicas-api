namespace GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs
{
    // ── Entrada ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Payload que envía el usuario al responder un caso por primera vez (POST).
    /// </summary>
    public class RespuestaUsuarioCreateDto
    {
        public int CasoId { get; set; }
        public int OpcionSeleccionadaId { get; set; }
    }

    /// <summary>
    /// Payload para actualizar una respuesta ya enviada (PUT).
    /// El casoId va en la ruta, no en el body.
    /// </summary>
    public class ActualizarRespuestaDto
    {
        public int OpcionSeleccionadaId { get; set; }
    }

    // ── Salida ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Resultado inmediato tras responder o actualizar.
    /// </summary>
    public class RespuestaResultadoDto
    {
        public int RespuestaId { get; set; }
        public bool EsCorrecta { get; set; }
        public string LetraSeleccionada { get; set; } = string.Empty;
        public string LetraCorrecta { get; set; } = string.Empty;
        public string Justificacion { get; set; } = string.Empty;

        // Todas las opciones con la marca de correcta
        public List<OpcionRespuestaResultadoDto> Opciones { get; set; } = new();
    }

    /// <summary>
    /// Historial de una respuesta del usuario.
    /// </summary>
    public class RespuestaUsuarioDto
    {
        public int Id { get; set; }
        public int CasoId { get; set; }
        public string CasoTitulo { get; set; } = string.Empty;
        public string CategoriaNombre { get; set; } = string.Empty;
        public string LetraSeleccionada { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; }
        public DateTime FechaRespuesta { get; set; }

        /// <summary>
        /// Fecha a partir de la cual el usuario puede volver a intentar este caso.
        /// FechaRespuesta + 1 hora.
        /// </summary>
        public DateTime DisponibleParaReintentoEn =>
            FechaRespuesta.AddHours(1);

        /// <summary>
        /// Indica si ya pasó la hora de espera y el usuario puede cambiar su respuesta.
        /// </summary>
        public bool PuedeReintentar =>
            DateTime.Now >= DisponibleParaReintentoEn;
    }

    /// <summary>
    /// Estadísticas globales del usuario.
    /// </summary>
    public class EstadisticasUsuarioDto
    {
        public int TotalRespondidos { get; set; }
        public int TotalCorrectos { get; set; }
        public int TotalIncorrectos { get; set; }
        public double PorcentajeAcierto { get; set; }
        public List<EstadisticasPorCategoriaDto> PorCategoria { get; set; } = new();
    }

    public class EstadisticasPorCategoriaDto
    {
        public string CategoriaNombre { get; set; } = string.Empty;
        public int Respondidos { get; set; }
        public int Correctos { get; set; }
        public double Porcentaje { get; set; }
    }
}