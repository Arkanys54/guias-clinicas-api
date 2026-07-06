using System.Text.Json.Serialization;

namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class PosicionNodoDto
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class AccionNodoDto
    {
        public string Etiqueta { get; set; } = "Siguiente";
        public string Accion { get; set; } = AccionesNodoMotorAlgoritmos.Next;
        public string NodoDestinoClave { get; set; } = string.Empty;
    }

    public class OpcionNodoDefinicionDto
    {
        public string Valor { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public string Icono { get; set; }
        public string Color { get; set; }
        public int Orden { get; set; } = 1;
        public int? PuntosAsignados { get; set; }
        public string NodoDestinoClave { get; set; } = string.Empty;
    }

    public class BloqueContenidoDefinicionDto
    {
        public string Tipo { get; set; } = TiposBloqueContenidoMotorAlgoritmos.Texto;
        public string Titulo { get; set; }
        public string Contenido { get; set; } = string.Empty;
        public CondicionDto Condicion { get; set; }
        public int Orden { get; set; } = 1;
        public string Icono { get; set; }
        public string ColorFondo { get; set; }
    }

    public class ReglaDecisionDefinicionDto
    {
        public int Prioridad { get; set; } = 1;
        public CondicionDto Condicion { get; set; }
        public string NodoDestinoClave { get; set; } = string.Empty;
        public string Descripcion { get; set; }
    }

    public class AsignacionContextoDefinicionDto
    {
        public string NombreVariable { get; set; } = string.Empty;
        public string Tipo { get; set; } = "string";
        public string Operacion { get; set; } = "set";
        public string Valor { get; set; } = string.Empty;
        public CondicionDto Condicion { get; set; }
        public string Descripcion { get; set; }
    }

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NodoSingleChoiceDefinicionDto), TiposNodoMotorAlgoritmos.SingleChoice)]
    [JsonDerivedType(typeof(NodoMultiChoiceDefinicionDto), TiposNodoMotorAlgoritmos.MultiChoice)]
    [JsonDerivedType(typeof(NodoNumericInputDefinicionDto), TiposNodoMotorAlgoritmos.NumericInput)]
    [JsonDerivedType(typeof(NodoDateInputDefinicionDto), TiposNodoMotorAlgoritmos.DateInput)]
    [JsonDerivedType(typeof(NodoBooleanDefinicionDto), TiposNodoMotorAlgoritmos.Boolean)]
    [JsonDerivedType(typeof(NodoTextInputDefinicionDto), TiposNodoMotorAlgoritmos.TextInput)]
    [JsonDerivedType(typeof(NodoResultDefinicionDto), TiposNodoMotorAlgoritmos.Result)]
    [JsonDerivedType(typeof(NodoInfoDefinicionDto), TiposNodoMotorAlgoritmos.Info)]
    [JsonDerivedType(typeof(NodoDecisionDefinicionDto), TiposNodoMotorAlgoritmos.Decision)]
    [JsonDerivedType(typeof(NodoComputedDefinicionDto), TiposNodoMotorAlgoritmos.Computed)]
    [JsonDerivedType(typeof(NodoAlertDefinicionDto), TiposNodoMotorAlgoritmos.Alert)]
    public abstract class DefinicionNodoDto
    {
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public string Icono { get; set; }
        public string Color { get; set; }
        public int? OrdenVisual { get; set; }
        public PosicionNodoDto Posicion { get; set; } = new();
        public bool EsTerminal { get; set; }

        [JsonIgnore]
        public abstract string Tipo { get; }
    }

    public class NodoSingleChoiceDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.SingleChoice;

        public string TituloPregunta { get; set; } = string.Empty;
        public string TextoAyuda { get; set; }
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
        public List<OpcionNodoDefinicionDto> Opciones { get; set; } = new();
    }

    public class NodoMultiChoiceDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.MultiChoice;

        public string TituloPregunta { get; set; } = string.Empty;
        public string TextoAyuda { get; set; }
        public bool PermiteSinSeleccion { get; set; } = true;
        public int MinSelecciones { get; set; }
        public int? MaxSelecciones { get; set; }
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
        public string NodoSiguienteClave { get; set; } = string.Empty;
        public List<OpcionNodoDefinicionDto> Opciones { get; set; } = new();
    }

    public class NodoNumericInputDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.NumericInput;

        public string TituloPregunta { get; set; } = string.Empty;
        public string Placeholder { get; set; }
        public string Unidad { get; set; }
        public decimal? Minimo { get; set; }
        public decimal? Maximo { get; set; }
        public decimal? Paso { get; set; }
        public bool Requerido { get; set; } = true;
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
        public string NodoSiguienteClave { get; set; } = string.Empty;
    }

    public class NodoDateInputDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.DateInput;

        public string TituloPregunta { get; set; } = string.Empty;
        public string Placeholder { get; set; }
        public bool Requerido { get; set; } = true;
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
        public string NodoSiguienteClave { get; set; } = string.Empty;
    }

    public class NodoBooleanDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Boolean;

        public string TituloPregunta { get; set; } = string.Empty;
        public string TextoAyuda { get; set; }
        public string EtiquetaVerdadero { get; set; } = "Si";
        public string EtiquetaFalso { get; set; } = "No";
        public string ValorVerdadero { get; set; } = "si";
        public string ValorFalso { get; set; } = "no";
        public string NodoDestinoVerdaderoClave { get; set; } = string.Empty;
        public string NodoDestinoFalsoClave { get; set; } = string.Empty;
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
    }

    public class NodoTextInputDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.TextInput;

        public string TituloPregunta { get; set; } = string.Empty;
        public string Placeholder { get; set; }
        public bool Requerido { get; set; }
        public int? MaxLength { get; set; }
        public string EtiquetaBotonContinuar { get; set; } = "Siguiente";
        public string NodoSiguienteClave { get; set; } = string.Empty;
    }

    public class NodoResultDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Result;

        public string Titulo { get; set; } = string.Empty;
        public string Subtitulo { get; set; }
        public List<BloqueContenidoDefinicionDto> Bloques { get; set; } = new();
        public AccionNodoDto Accion { get; set; }
    }

    public class NodoInfoDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Info;

        public string Titulo { get; set; } = string.Empty;
        public string Subtitulo { get; set; }
        public List<BloqueContenidoDefinicionDto> Bloques { get; set; } = new();
        public AccionNodoDto Accion { get; set; }
    }

    public class NodoAlertDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Alert;

        public string Titulo { get; set; } = string.Empty;
        public string Severidad { get; set; } = "alta";
        public List<BloqueContenidoDefinicionDto> Bloques { get; set; } = new();
        public AccionNodoDto Accion { get; set; }
    }

    public class NodoDecisionDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Decision;

        public List<ReglaDecisionDefinicionDto> Reglas { get; set; } = new();
        public string NodoDestinoPorDefectoClave { get; set; } = string.Empty;
    }

    public class NodoComputedDefinicionDto : DefinicionNodoDto
    {
        public override string Tipo => TiposNodoMotorAlgoritmos.Computed;

        public List<AsignacionContextoDefinicionDto> Asignaciones { get; set; } = new();
        public string NodoSiguienteClave { get; set; } = string.Empty;
    }
}
