namespace GuiasClinicasAPI.DTOs.Assistant
{
    public class AssistantQueryRequestDto
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? AlgoritmoId { get; set; }
        public string? NodoClave { get; set; }
        public string? CategoriaClave { get; set; }
        public int LimiteContexto { get; set; } = 5;
    }

    public class AssistantClassifyIntentRequestDto
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? AlgoritmoId { get; set; }
        public string? NodoClave { get; set; }
    }

    public class AssistantExplainNodeRequestDto
    {
        public int AlgoritmoId { get; set; }
        public string NodoClave { get; set; } = string.Empty;
        public string? Pregunta { get; set; }
    }
}
