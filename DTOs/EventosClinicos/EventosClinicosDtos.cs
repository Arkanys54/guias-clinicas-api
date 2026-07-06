using GuiasClinicasAPI.DTOs;

namespace GuiasClinicasAPI.DTOs.EventosClinicos
{
    public class SimularEventoClinicoRequestDto
    {
        public int PacienteId { get; set; }
        public int? MedicoId { get; set; }
        public string TipoEvento { get; set; }
        public string? Subtipo { get; set; }
        public string ValorPrincipal { get; set; }
        public string? Unidad { get; set; }
        public bool EsCritico { get; set; }
        public DateTime? FechaEvento { get; set; }
        public string? Observaciones { get; set; }
        public string? PayloadJson { get; set; }
    }

    public class EventoClinicoResumenDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public string PacienteNombre { get; set; }
        public int MedicoId { get; set; }
        public string MedicoNombre { get; set; }
        public string TipoEvento { get; set; }
        public string? Subtipo { get; set; }
        public string ValorPrincipal { get; set; }
        public string? Unidad { get; set; }
        public string Origen { get; set; }
        public string Estado { get; set; }
        public bool EsCritico { get; set; }
        public bool Procesado { get; set; }
        public DateTime FechaEvento { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int AlertasGeneradas { get; set; }
        public string? HallazgoClave { get; set; }
        public string? TerminoInterpretado { get; set; }
    }

    public class EventoClinicoDetalleDto : EventoClinicoResumenDto
    {
        public string? Observaciones { get; set; }
        public string? PayloadJson { get; set; }
        public List<AlertaClinicaResumenDto> Alertas { get; set; } = new();
        public List<RecomendacionDetalleDto> Recomendaciones { get; set; } = new();
    }
}

