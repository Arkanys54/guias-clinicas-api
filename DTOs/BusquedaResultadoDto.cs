using System;
using System.Collections.Generic;

namespace GuiasClinicasAPI.DTOs
{
    public class BusquedaResultadoDto
    {
        public int HallazgoId { get; set; }
        public string HallazgoNombre { get; set; }
        public string HallazgoDescripcion { get; set; }
        public double RelevanciaScore { get; set; }
        public List<RecomendacionDetalleDto> Recomendaciones { get; set; } = new List<RecomendacionDetalleDto>();
    }

    /// <summary>
    /// NUEVO: DTO para sugerencias en tiempo real mientras se escribe
    /// </summary>
    public class SugerenciaHallazgoDto
    {
        public int HallazgoId { get; set; }
        public string HallazgoNombre { get; set; }
        public string HallazgoDescripcionResumida { get; set; }
        public double RelevanciaScore { get; set; }
    }

    public class RecomendacionDetalleDto
    {
        public int RecomendacionId { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public string Justificacion { get; set; }
        public int Prioridad { get; set; }
        public GuiaClinicaDto GuiaClinica { get; set; }
    }

    public class GuiaClinicaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string EnlaceDocumento { get; set; }
        public string NivelEvidencia { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }
}