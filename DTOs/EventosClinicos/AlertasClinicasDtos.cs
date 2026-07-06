using GuiasClinicasAPI.DTOs;

namespace GuiasClinicasAPI.DTOs.EventosClinicos
{
    public class AlertaClinicaResumenDto
    {
        public int Id { get; set; }
        public int EventoClinicoId { get; set; }
        public int PacienteId { get; set; }
        public string PacienteNombre { get; set; }
        public int MedicoId { get; set; }
        public string MedicoNombre { get; set; }
        public string TipoAlerta { get; set; }
        public string Titulo { get; set; }
        public string Mensaje { get; set; }
        public string Nivel { get; set; }
        public bool Leida { get; set; }
        public bool Resuelta { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaLectura { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public string? ResumenRecomendaciones { get; set; }
        public string? HallazgoClave { get; set; }
        public int? AlgoritmoSugeridoId { get; set; }
        public string? AlgoritmoSugeridoNombre { get; set; }
    }

    public class AlertaClinicaDetalleDto : AlertaClinicaResumenDto
    {
        public EventoClinicoResumenDto? EventoClinico { get; set; }
        public List<RecomendacionDetalleDto> Recomendaciones { get; set; } = new();
        public string? DatosAccionJson { get; set; }
        public string? TerminoInterpretado { get; set; }
    }

    public class PollAlertasClinicasDto
    {
        public bool HayNuevasAlertas { get; set; }
        public int CantidadNuevas { get; set; }
        public int CantidadNoLeidas { get; set; }
        public DateTime FechaServidor { get; set; }
        public DateTime? UltimaFechaAlerta { get; set; }
        public List<AlertaClinicaResumenDto> Alertas { get; set; } = new();
    }
}
