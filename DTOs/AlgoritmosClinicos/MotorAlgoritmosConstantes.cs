namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public static class TiposNodoMotorAlgoritmos
    {
        public const string SingleChoice = "single_choice";
        public const string MultiChoice = "multi_choice";
        public const string NumericInput = "numeric_input";
        public const string DateInput = "date_input";
        public const string Boolean = "boolean";
        public const string TextInput = "text_input";
        public const string Result = "result";
        public const string Info = "info";
        public const string Decision = "decision";
        public const string Computed = "computed";
        public const string Alert = "alert";

        public static readonly HashSet<string> Todos = new(StringComparer.OrdinalIgnoreCase)
        {
            SingleChoice,
            MultiChoice,
            NumericInput,
            DateInput,
            Boolean,
            TextInput,
            Result,
            Info,
            Decision,
            Computed,
            Alert
        };

        public static bool EsValido(string tipo) => !string.IsNullOrWhiteSpace(tipo) && Todos.Contains(tipo);
    }

    public static class TiposBloqueContenidoMotorAlgoritmos
    {
        public const string Texto = "texto";
        public const string Tratamiento = "tratamiento";
        public const string Alerta = "alerta";
        public const string Bala = "bala";
        public const string Titulo = "titulo";
        public const string Divisor = "divisor";
        public const string Medicamento = "medicamento";
        public const string Imagen = "imagen";

        public static readonly HashSet<string> Todos = new(StringComparer.OrdinalIgnoreCase)
        {
            Texto,
            Tratamiento,
            Alerta,
            Bala,
            Titulo,
            Divisor,
            Medicamento,
            Imagen
        };

        public static bool EsValido(string tipo) => !string.IsNullOrWhiteSpace(tipo) && Todos.Contains(tipo);
    }

    public static class OperadoresCondicionMotorAlgoritmos
    {
        public const string And = "and";
        public const string Or = "or";
        public const string Not = "not";

        public static readonly HashSet<string> Todos = new(StringComparer.OrdinalIgnoreCase)
        {
            And,
            Or,
            Not
        };

        public static bool EsValido(string operador) => !string.IsNullOrWhiteSpace(operador) && Todos.Contains(operador);
    }

    public static class OperacionesPredicadoMotorAlgoritmos
    {
        public const string ResponseEquals = "response_equals";
        public const string ResponseIncludes = "response_includes";
        public const string ResponseNotIncludes = "response_not_includes";
        public const string ResponseCountGte = "response_count_gte";
        public const string ResponseCountEquals = "response_count_equals";
        public const string ContextEquals = "context_equals";
        public const string ContextNotEquals = "context_not_equals";
        public const string ContextGte = "context_gte";
        public const string ContextLte = "context_lte";
        public const string ContextExists = "context_exists";

        public static readonly HashSet<string> Todas = new(StringComparer.OrdinalIgnoreCase)
        {
            ResponseEquals,
            ResponseIncludes,
            ResponseNotIncludes,
            ResponseCountGte,
            ResponseCountEquals,
            ContextEquals,
            ContextNotEquals,
            ContextGte,
            ContextLte,
            ContextExists
        };

        public static bool EsValida(string operacion) => !string.IsNullOrWhiteSpace(operacion) && Todas.Contains(operacion);

        public static bool EsOperacionRespuesta(string operacion) =>
            operacion == ResponseEquals ||
            operacion == ResponseIncludes ||
            operacion == ResponseNotIncludes ||
            operacion == ResponseCountGte ||
            operacion == ResponseCountEquals;

        public static bool EsOperacionContexto(string operacion) =>
            operacion == ContextEquals ||
            operacion == ContextNotEquals ||
            operacion == ContextGte ||
            operacion == ContextLte ||
            operacion == ContextExists;
    }

    public static class AccionesNodoMotorAlgoritmos
    {
        public const string Next = "next";
        public const string Restart = "restart";
        public const string Finish = "finish";

        public static readonly HashSet<string> Todas = new(StringComparer.OrdinalIgnoreCase)
        {
            Next,
            Restart,
            Finish
        };

        public static bool EsValida(string accion) => !string.IsNullOrWhiteSpace(accion) && Todas.Contains(accion);
    }

    public static class EstadosDefinicionAlgoritmoMotor
    {
        public const string Borrador = "borrador";
        public const string EnRevision = "en_revision";
        public const string Publicado = "publicado";
        public const string Deprecado = "deprecado";

        public static readonly HashSet<string> Todos = new(StringComparer.OrdinalIgnoreCase)
        {
            Borrador,
            EnRevision,
            Publicado,
            Deprecado
        };

        public static bool EsValido(string estado) => !string.IsNullOrWhiteSpace(estado) && Todos.Contains(estado);
    }
}
