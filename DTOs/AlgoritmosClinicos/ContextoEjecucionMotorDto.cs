namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class SnapshotContextoEjecucionDto
    {
        public List<RespuestaNodoSnapshotDto> Respuestas { get; set; } = new();
        public List<VariableContextoSnapshotDto> Variables { get; set; } = new();
    }

    public class RespuestaNodoSnapshotDto
    {
        public string NodoClave { get; set; } = string.Empty;
        public string TipoRespuesta { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public List<string> Valores { get; set; } = new();
        public decimal? ValorNumerico { get; set; }
        public bool? ValorBooleano { get; set; }
        public DateTime? ValorFecha { get; set; }
        public int NumeroIntento { get; set; } = 1;
    }

    public class VariableContextoSnapshotDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public DateTime FechaCalculo { get; set; } = DateTime.UtcNow;
    }
}
