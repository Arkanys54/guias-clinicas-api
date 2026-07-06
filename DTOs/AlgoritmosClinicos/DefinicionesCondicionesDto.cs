using System.Text.Json.Serialization;

namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(GrupoCondicionDto), "group")]
    [JsonDerivedType(typeof(PredicadoCondicionDto), "predicate")]
    public abstract class CondicionDto
    {
    }

    public class GrupoCondicionDto : CondicionDto
    {
        public string Operador { get; set; } = OperadoresCondicionMotorAlgoritmos.And;
        public List<CondicionDto> Condiciones { get; set; } = new();
    }

    public class PredicadoCondicionDto : CondicionDto
    {
        public string Operacion { get; set; } = OperacionesPredicadoMotorAlgoritmos.ResponseEquals;
        public string NodoClave { get; set; } = string.Empty;
        public string VariableContexto { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public List<string> Valores { get; set; } = new();
        public decimal? ValorNumerico { get; set; }
        public bool? ValorBooleano { get; set; }
        public DateTime? ValorFecha { get; set; }
    }
}
