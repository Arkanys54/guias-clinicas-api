namespace GuiasClinicasAPI.DTOs.Assistant
{
    public class AssistantIntentResultDto
    {
        public string Intent { get; set; } = AssistantIntentTypes.Search;
        public string Razon { get; set; } = string.Empty;
        public string Confianza { get; set; } = "media";
    }

    public class AssistantResponseDto
    {
        public string MensajeUsuario { get; set; } = string.Empty;
        public string Intent { get; set; } = AssistantIntentTypes.Search;
        public string Message { get; set; } = string.Empty;
        public string Provider { get; set; } = "local";
        public string? Model { get; set; }
        public bool FueGeneradoPorLlm { get; set; }
        public bool TieneContexto { get; set; }
        public List<AssistantCitationDto> Citations { get; set; } = new();
        public List<AssistantActionDto> Actions { get; set; } = new();
        public List<string> Advertencias { get; set; } = new();
        public AssistantNodeContextDto? NodeContext { get; set; }
    }

    public class AssistantCitationDto
    {
        public string TipoFuente { get; set; } = string.Empty;
        public int? IdFuente { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public string? Evidencia { get; set; }
        public int Prioridad { get; set; }
    }

    public class AssistantActionDto
    {
        public string Type { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public int? AlgorithmId { get; set; }
        public int? VersionId { get; set; }
        public string? AlgorithmKey { get; set; }
        public string? NodoClave { get; set; }
        public string? SearchTerm { get; set; }
        public string? Route { get; set; }
    }

    public class AssistantNodeContextDto
    {
        public int AlgoritmoId { get; set; }
        public string AlgoritmoNombre { get; set; } = string.Empty;
        public string NodoClave { get; set; } = string.Empty;
        public string NodoTipo { get; set; } = string.Empty;
        public string TituloVisible { get; set; } = string.Empty;
        public string Resumen { get; set; } = string.Empty;
    }

    public class AssistantSuggestionDto
    {
        public string Tipo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int? AlgoritmoId { get; set; }
        public string? NodoClave { get; set; }
        public string? Valor { get; set; }
    }

    public class AssistantProviderStatusDto
    {
        public string Provider { get; set; } = "gemini";
        public string? Model { get; set; }
        public bool Habilitado { get; set; }
        public bool Configurado { get; set; }
        public string ModoOperacion { get; set; } = "fallback_local";
    }

    public static class AssistantIntentTypes
    {
        public const string Search = "search";
        public const string Navigate = "navigate";
        public const string Explain = "explain";
    }

    public static class AssistantActionTypes
    {
        public const string OpenAlgorithm = "open_algorithm";
        public const string OpenAlgorithmsCatalog = "open_algorithms_catalog";
        public const string OpenSearch = "open_search";
        public const string ExplainNode = "explain_current_node";
    }
}
