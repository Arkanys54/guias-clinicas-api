using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;

namespace GuiasClinicasAPI.Services
{
    public interface IValidadorDefinicionAlgoritmoService
    {
        ResultadoValidacionDefinicionAlgoritmoDto Validar(DefinicionAlgoritmoDto definicion);
    }

    public class ValidadorDefinicionAlgoritmoService : IValidadorDefinicionAlgoritmoService
    {
        public ResultadoValidacionDefinicionAlgoritmoDto Validar(DefinicionAlgoritmoDto definicion)
        {
            var resultado = new ResultadoValidacionDefinicionAlgoritmoDto();

            if (definicion == null)
            {
                resultado.AgregarError("algoritmo.nulo", "La definición del algoritmo no puede ser nula.");
                return resultado;
            }

            ValidarCabecera(definicion, resultado);

            if (definicion.Nodos == null || definicion.Nodos.Count == 0)
            {
                resultado.AgregarError("algoritmo.sin_nodos", "La definición debe incluir al menos un nodo.");
                return resultado;
            }

            var clavesNodos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var nodo in definicion.Nodos)
            {
                if (string.IsNullOrWhiteSpace(nodo.Clave))
                {
                    resultado.AgregarError("nodo.clave_requerida", "Todos los nodos deben tener una clave.", ruta: "nodos");
                    continue;
                }

                if (!clavesNodos.Add(nodo.Clave))
                {
                    resultado.AgregarError(
                        "nodo.clave_duplicada",
                        $"La clave de nodo '{nodo.Clave}' está repetida.",
                        nodo.Clave,
                        $"nodos/{nodo.Clave}");
                }
            }

            if (string.IsNullOrWhiteSpace(definicion.NodoInicioClave))
            {
                resultado.AgregarError("algoritmo.nodo_inicio_requerido", "La definición debe indicar un nodo de inicio.");
            }
            else if (!clavesNodos.Contains(definicion.NodoInicioClave))
            {
                resultado.AgregarError(
                    "algoritmo.nodo_inicio_inexistente",
                    $"El nodo de inicio '{definicion.NodoInicioClave}' no existe en la definición.");
            }

            var variablesContexto = ObtenerVariablesContexto(definicion, resultado);

            foreach (var nodo in definicion.Nodos)
            {
                ValidarNodo(nodo, clavesNodos, variablesContexto, resultado);
            }

            if (!string.IsNullOrWhiteSpace(definicion.NodoInicioClave) && clavesNodos.Contains(definicion.NodoInicioClave))
            {
                ValidarAlcance(definicion, clavesNodos, resultado);
            }

            return resultado;
        }

        private static void ValidarCabecera(
            DefinicionAlgoritmoDto definicion,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (string.IsNullOrWhiteSpace(definicion.Clave))
                resultado.AgregarError("algoritmo.clave_requerida", "El algoritmo debe tener una clave estable.");

            if (string.IsNullOrWhiteSpace(definicion.Nombre))
                resultado.AgregarError("algoritmo.nombre_requerido", "El algoritmo debe tener un nombre.");

            if (string.IsNullOrWhiteSpace(definicion.VersionClave))
                resultado.AgregarError("algoritmo.version_clave_requerida", "La versión debe tener una clave estable.");

            if (definicion.NumeroVersion < 1)
                resultado.AgregarError("algoritmo.numero_version_invalido", "El número de versión debe ser mayor o igual a 1.");

            if (!EstadosDefinicionAlgoritmoMotor.EsValido(definicion.Estado))
            {
                resultado.AgregarError(
                    "algoritmo.estado_invalido",
                    $"El estado '{definicion.Estado}' no es válido para una definición del motor.");
            }
        }

        private static HashSet<string> ObtenerVariablesContexto(
            DefinicionAlgoritmoDto definicion,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            var variables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var variable in definicion.VariablesIniciales)
            {
                if (string.IsNullOrWhiteSpace(variable.Nombre))
                {
                    resultado.AgregarError(
                        "contexto.nombre_requerido",
                        "Las variables iniciales deben tener nombre.",
                        ruta: "variablesIniciales");
                    continue;
                }

                variables.Add(variable.Nombre);
            }

            foreach (var nodo in definicion.Nodos.OfType<NodoComputedDefinicionDto>())
            {
                foreach (var asignacion in nodo.Asignaciones)
                {
                    if (string.IsNullOrWhiteSpace(asignacion.NombreVariable))
                    {
                        resultado.AgregarError(
                            "computed.variable_requerida",
                            "Las asignaciones computed deben indicar el nombre de la variable.",
                            nodo.Clave,
                            $"nodos/{nodo.Clave}/asignaciones");
                        continue;
                    }

                    variables.Add(asignacion.NombreVariable);
                }
            }

            return variables;
        }

        private static void ValidarNodo(
            DefinicionNodoDto nodo,
            HashSet<string> clavesNodos,
            HashSet<string> variablesContexto,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (!TiposNodoMotorAlgoritmos.EsValido(nodo.Tipo))
            {
                resultado.AgregarError(
                    "nodo.tipo_invalido",
                    $"El nodo '{nodo.Clave}' usa un tipo no soportado: '{nodo.Tipo}'.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}");
            }

            if (string.IsNullOrWhiteSpace(nodo.Nombre))
            {
                resultado.AgregarError(
                    "nodo.nombre_requerido",
                    "Cada nodo debe tener un nombre.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}");
            }

            switch (nodo)
            {
                case NodoSingleChoiceDefinicionDto singleChoice:
                    ValidarNodoSingleChoice(singleChoice, clavesNodos, resultado);
                    break;
                case NodoMultiChoiceDefinicionDto multiChoice:
                    ValidarNodoMultiChoice(multiChoice, clavesNodos, resultado);
                    break;
                case NodoNumericInputDefinicionDto numericInput:
                    ValidarNodoConSiguiente(numericInput.NodoSiguienteClave, numericInput.EsTerminal, clavesNodos, resultado, numericInput.Clave, "numeric_input");
                    if (numericInput.Minimo.HasValue && numericInput.Maximo.HasValue && numericInput.Minimo > numericInput.Maximo)
                    {
                        resultado.AgregarError(
                            "numeric_input.rango_invalido",
                            "El mínimo no puede ser mayor que el máximo.",
                            numericInput.Clave,
                            $"nodos/{numericInput.Clave}");
                    }
                    break;
                case NodoDateInputDefinicionDto dateInput:
                    ValidarNodoConSiguiente(dateInput.NodoSiguienteClave, dateInput.EsTerminal, clavesNodos, resultado, dateInput.Clave, "date_input");
                    break;
                case NodoBooleanDefinicionDto booleanNode:
                    ValidarNodoBoolean(booleanNode, clavesNodos, resultado);
                    break;
                case NodoTextInputDefinicionDto textInput:
                    ValidarNodoConSiguiente(textInput.NodoSiguienteClave, textInput.EsTerminal, clavesNodos, resultado, textInput.Clave, "text_input");
                    break;
                case NodoResultDefinicionDto resultNode:
                    ValidarNodoSalida(resultNode.Bloques, resultNode.Accion, resultNode.EsTerminal, clavesNodos, variablesContexto, resultado, resultNode.Clave, "result");
                    break;
                case NodoInfoDefinicionDto infoNode:
                    ValidarNodoSalida(infoNode.Bloques, infoNode.Accion, infoNode.EsTerminal, clavesNodos, variablesContexto, resultado, infoNode.Clave, "info", soloBloquesFijos: true);
                    break;
                case NodoAlertDefinicionDto alertNode:
                    ValidarNodoSalida(alertNode.Bloques, alertNode.Accion, alertNode.EsTerminal, clavesNodos, variablesContexto, resultado, alertNode.Clave, "alert");
                    break;
                case NodoDecisionDefinicionDto decisionNode:
                    ValidarNodoDecision(decisionNode, clavesNodos, variablesContexto, resultado);
                    break;
                case NodoComputedDefinicionDto computedNode:
                    ValidarNodoComputed(computedNode, clavesNodos, variablesContexto, resultado);
                    break;
            }
        }

        private static void ValidarNodoSingleChoice(
            NodoSingleChoiceDefinicionDto nodo,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (nodo.Opciones.Count == 0)
            {
                resultado.AgregarError(
                    "single_choice.sin_opciones",
                    "Un nodo single_choice debe tener al menos una opción.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}/opciones");
                return;
            }

            var valores = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < nodo.Opciones.Count; i++)
            {
                var opcion = nodo.Opciones[i];
                var ruta = $"nodos/{nodo.Clave}/opciones/{i}";

                if (string.IsNullOrWhiteSpace(opcion.Etiqueta))
                    resultado.AgregarError("opcion.etiqueta_requerida", "Cada opción debe tener etiqueta.", nodo.Clave, ruta);

                if (string.IsNullOrWhiteSpace(opcion.Valor))
                {
                    resultado.AgregarError("opcion.valor_requerido", "Cada opción debe tener valor.", nodo.Clave, ruta);
                }
                else if (!valores.Add(opcion.Valor))
                {
                    resultado.AgregarError("opcion.valor_duplicado", $"El valor '{opcion.Valor}' está repetido.", nodo.Clave, ruta);
                }

                ValidarReferenciaNodo(opcion.NodoDestinoClave, clavesNodos, resultado, nodo.Clave, ruta, "opcion.destino_invalido");
            }
        }

        private static void ValidarNodoMultiChoice(
            NodoMultiChoiceDefinicionDto nodo,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (nodo.Opciones.Count == 0)
            {
                resultado.AgregarError(
                    "multi_choice.sin_opciones",
                    "Un nodo multi_choice debe tener al menos una opción.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}/opciones");
            }

            if (nodo.MinSelecciones < 0)
            {
                resultado.AgregarError(
                    "multi_choice.min_invalido",
                    "El mínimo de selecciones no puede ser negativo.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}");
            }

            if (nodo.MaxSelecciones.HasValue && nodo.MaxSelecciones < nodo.MinSelecciones)
            {
                resultado.AgregarError(
                    "multi_choice.max_invalido",
                    "El máximo de selecciones no puede ser menor que el mínimo.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}");
            }

            ValidarNodoConSiguiente(nodo.NodoSiguienteClave, nodo.EsTerminal, clavesNodos, resultado, nodo.Clave, "multi_choice");
        }

        private static void ValidarNodoBoolean(
            NodoBooleanDefinicionDto nodo,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (string.Equals(nodo.ValorVerdadero, nodo.ValorFalso, StringComparison.OrdinalIgnoreCase))
            {
                resultado.AgregarError(
                    "boolean.valores_duplicados",
                    "Los valores verdadero y falso deben ser distintos.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}");
            }

            ValidarReferenciaNodo(
                nodo.NodoDestinoVerdaderoClave,
                clavesNodos,
                resultado,
                nodo.Clave,
                $"nodos/{nodo.Clave}/true",
                "boolean.destino_true_invalido");

            ValidarReferenciaNodo(
                nodo.NodoDestinoFalsoClave,
                clavesNodos,
                resultado,
                nodo.Clave,
                $"nodos/{nodo.Clave}/false",
                "boolean.destino_false_invalido");
        }

        private static void ValidarNodoDecision(
            NodoDecisionDefinicionDto nodo,
            HashSet<string> clavesNodos,
            HashSet<string> variablesContexto,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (nodo.Reglas.Count == 0)
            {
                resultado.AgregarError(
                    "decision.sin_reglas",
                    "Un nodo decision debe incluir al menos una regla.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}/reglas");
            }

            for (var i = 0; i < nodo.Reglas.Count; i++)
            {
                var regla = nodo.Reglas[i];
                var ruta = $"nodos/{nodo.Clave}/reglas/{i}";

                if (regla.Condicion == null)
                {
                    resultado.AgregarError("decision.condicion_requerida", "Cada regla debe incluir una condición.", nodo.Clave, ruta);
                }
                else
                {
                    ValidarCondicion(regla.Condicion, clavesNodos, variablesContexto, resultado, nodo.Clave, ruta);
                }

                ValidarReferenciaNodo(regla.NodoDestinoClave, clavesNodos, resultado, nodo.Clave, ruta, "decision.destino_invalido");
            }

            ValidarReferenciaNodo(
                nodo.NodoDestinoPorDefectoClave,
                clavesNodos,
                resultado,
                nodo.Clave,
                $"nodos/{nodo.Clave}/default",
                "decision.default_invalido");
        }

        private static void ValidarNodoComputed(
            NodoComputedDefinicionDto nodo,
            HashSet<string> clavesNodos,
            HashSet<string> variablesContexto,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            if (nodo.Asignaciones.Count == 0)
            {
                resultado.AgregarAdvertencia(
                    "computed.sin_asignaciones",
                    "El nodo computed no tiene asignaciones. Considera usar un nodo decision o eliminarlo.",
                    nodo.Clave,
                    $"nodos/{nodo.Clave}/asignaciones");
            }

            var variablesNodo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < nodo.Asignaciones.Count; i++)
            {
                var asignacion = nodo.Asignaciones[i];
                var ruta = $"nodos/{nodo.Clave}/asignaciones/{i}";

                if (string.IsNullOrWhiteSpace(asignacion.NombreVariable))
                {
                    resultado.AgregarError("computed.variable_requerida", "Cada asignación debe indicar nombre de variable.", nodo.Clave, ruta);
                }
                else if (!variablesNodo.Add(asignacion.NombreVariable))
                {
                    resultado.AgregarError("computed.variable_duplicada", $"La variable '{asignacion.NombreVariable}' está repetida dentro del nodo.", nodo.Clave, ruta);
                }

                if (asignacion.Condicion != null)
                {
                    ValidarCondicion(asignacion.Condicion, clavesNodos, variablesContexto, resultado, nodo.Clave, ruta);
                }
            }

            ValidarNodoConSiguiente(nodo.NodoSiguienteClave, nodo.EsTerminal, clavesNodos, resultado, nodo.Clave, "computed");
        }

        private static void ValidarNodoSalida(
            List<BloqueContenidoDefinicionDto> bloques,
            AccionNodoDto accion,
            bool esTerminal,
            HashSet<string> clavesNodos,
            HashSet<string> variablesContexto,
            ResultadoValidacionDefinicionAlgoritmoDto resultado,
            string nodoClave,
            string tipoNodo,
            bool soloBloquesFijos = false)
        {
            if (bloques.Count == 0)
            {
                resultado.AgregarAdvertencia(
                    $"{tipoNodo}.sin_bloques",
                    $"El nodo {tipoNodo} no tiene bloques de contenido.",
                    nodoClave,
                    $"nodos/{nodoClave}/bloques");
            }

            for (var i = 0; i < bloques.Count; i++)
            {
                var bloque = bloques[i];
                var ruta = $"nodos/{nodoClave}/bloques/{i}";

                if (!TiposBloqueContenidoMotorAlgoritmos.EsValido(bloque.Tipo))
                {
                    resultado.AgregarError(
                        "bloque.tipo_invalido",
                        $"El bloque usa un tipo no soportado: '{bloque.Tipo}'.",
                        nodoClave,
                        ruta);
                }

                if (string.IsNullOrWhiteSpace(bloque.Contenido))
                {
                    resultado.AgregarAdvertencia(
                        "bloque.contenido_vacio",
                        "El bloque no tiene contenido.",
                        nodoClave,
                        ruta);
                }

                if (bloque.Condicion != null)
                {
                    if (soloBloquesFijos)
                    {
                        resultado.AgregarAdvertencia(
                            "bloque.condicion_en_info",
                            "Los nodos info deberían usar bloques fijos. Si necesitas condicionales, considera un nodo result.",
                            nodoClave,
                            ruta);
                    }

                    ValidarCondicion(bloque.Condicion, clavesNodos, variablesContexto, resultado, nodoClave, ruta);
                }
            }

            ValidarAccion(accion, esTerminal, clavesNodos, resultado, nodoClave, tipoNodo);
        }

        private static void ValidarAccion(
            AccionNodoDto accion,
            bool esTerminal,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado,
            string nodoClave,
            string tipoNodo)
        {
            if (esTerminal)
            {
                if (accion != null && !string.IsNullOrWhiteSpace(accion.NodoDestinoClave))
                {
                    resultado.AgregarError(
                        $"{tipoNodo}.terminal_con_destino",
                        $"El nodo {tipoNodo} está marcado como terminal y no debería tener destino siguiente.",
                        nodoClave,
                        $"nodos/{nodoClave}/accion");
                }

                return;
            }

            if (accion == null)
            {
                resultado.AgregarError(
                    $"{tipoNodo}.accion_requerida",
                    $"El nodo {tipoNodo} debe definir una acción.",
                    nodoClave,
                    $"nodos/{nodoClave}/accion");
                return;
            }

            if (!AccionesNodoMotorAlgoritmos.EsValida(accion.Accion))
            {
                resultado.AgregarError(
                    "accion.tipo_invalido",
                    $"La acción '{accion.Accion}' no es válida.",
                    nodoClave,
                    $"nodos/{nodoClave}/accion");
            }

            if (accion.Accion == AccionesNodoMotorAlgoritmos.Next)
            {
                ValidarReferenciaNodo(
                    accion.NodoDestinoClave,
                    clavesNodos,
                    resultado,
                    nodoClave,
                    $"nodos/{nodoClave}/accion",
                    "accion.destino_invalido");
            }
        }

        private static void ValidarNodoConSiguiente(
            string nodoSiguienteClave,
            bool esTerminal,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado,
            string nodoClave,
            string tipoNodo)
        {
            if (esTerminal)
            {
                if (!string.IsNullOrWhiteSpace(nodoSiguienteClave))
                {
                    resultado.AgregarError(
                        $"{tipoNodo}.terminal_con_siguiente",
                        $"El nodo {tipoNodo} está marcado como terminal y no debería definir un siguiente nodo.",
                        nodoClave,
                        $"nodos/{nodoClave}");
                }

                return;
            }

            ValidarReferenciaNodo(
                nodoSiguienteClave,
                clavesNodos,
                resultado,
                nodoClave,
                $"nodos/{nodoClave}",
                $"{tipoNodo}.siguiente_invalido");
        }

        private static void ValidarCondicion(
            CondicionDto condicion,
            HashSet<string> clavesNodos,
            HashSet<string> variablesContexto,
            ResultadoValidacionDefinicionAlgoritmoDto resultado,
            string nodoClave,
            string ruta)
        {
            switch (condicion)
            {
                case GrupoCondicionDto grupo:
                    if (!OperadoresCondicionMotorAlgoritmos.EsValido(grupo.Operador))
                    {
                        resultado.AgregarError(
                            "condicion.operador_invalido",
                            $"El operador '{grupo.Operador}' no es válido.",
                            nodoClave,
                            ruta);
                    }

                    if (grupo.Condiciones.Count == 0)
                    {
                        resultado.AgregarError(
                            "condicion.grupo_vacio",
                            "Un grupo de condiciones debe contener al menos una condición.",
                            nodoClave,
                            ruta);
                    }

                    for (var i = 0; i < grupo.Condiciones.Count; i++)
                    {
                        ValidarCondicion(grupo.Condiciones[i], clavesNodos, variablesContexto, resultado, nodoClave, $"{ruta}/condiciones/{i}");
                    }
                    break;

                case PredicadoCondicionDto predicado:
                    if (!OperacionesPredicadoMotorAlgoritmos.EsValida(predicado.Operacion))
                    {
                        resultado.AgregarError(
                            "condicion.predicado_invalido",
                            $"La operación '{predicado.Operacion}' no es válida.",
                            nodoClave,
                            ruta);
                        return;
                    }

                    if (OperacionesPredicadoMotorAlgoritmos.EsOperacionRespuesta(predicado.Operacion))
                    {
                        if (string.IsNullOrWhiteSpace(predicado.NodoClave))
                        {
                            resultado.AgregarError("condicion.nodo_requerido", "La condición debe indicar un nodo de referencia.", nodoClave, ruta);
                        }
                        else if (!clavesNodos.Contains(predicado.NodoClave))
                        {
                            resultado.AgregarError(
                                "condicion.nodo_inexistente",
                                $"La condición referencia el nodo inexistente '{predicado.NodoClave}'.",
                                nodoClave,
                                ruta);
                        }
                    }

                    if (OperacionesPredicadoMotorAlgoritmos.EsOperacionContexto(predicado.Operacion))
                    {
                        if (string.IsNullOrWhiteSpace(predicado.VariableContexto))
                        {
                            resultado.AgregarError("condicion.variable_contexto_requerida", "La condición debe indicar una variable de contexto.", nodoClave, ruta);
                        }
                        else if (!variablesContexto.Contains(predicado.VariableContexto))
                        {
                            resultado.AgregarAdvertencia(
                                "condicion.variable_contexto_desconocida",
                                $"La variable de contexto '{predicado.VariableContexto}' no está definida en la declaración actual.",
                                nodoClave,
                                ruta);
                        }
                    }

                    if (!TieneValorConfigurado(predicado) &&
                        predicado.Operacion != OperacionesPredicadoMotorAlgoritmos.ContextExists)
                    {
                        resultado.AgregarError(
                            "condicion.valor_requerido",
                            "La condición requiere al menos un valor de comparación.",
                            nodoClave,
                            ruta);
                    }
                    break;
            }
        }

        private static bool TieneValorConfigurado(PredicadoCondicionDto predicado)
        {
            return !string.IsNullOrWhiteSpace(predicado.Valor) ||
                   predicado.Valores.Count > 0 ||
                   predicado.ValorNumerico.HasValue ||
                   predicado.ValorBooleano.HasValue ||
                   predicado.ValorFecha.HasValue;
        }

        private static void ValidarReferenciaNodo(
            string nodoDestinoClave,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado,
            string nodoClave,
            string ruta,
            string codigo)
        {
            if (string.IsNullOrWhiteSpace(nodoDestinoClave))
            {
                resultado.AgregarError(codigo, "La referencia al nodo destino es obligatoria.", nodoClave, ruta);
                return;
            }

            if (!clavesNodos.Contains(nodoDestinoClave))
            {
                resultado.AgregarError(
                    codigo,
                    $"La referencia al nodo destino '{nodoDestinoClave}' no existe.",
                    nodoClave,
                    ruta);
            }
        }

        private static void ValidarAlcance(
            DefinicionAlgoritmoDto definicion,
            HashSet<string> clavesNodos,
            ResultadoValidacionDefinicionAlgoritmoDto resultado)
        {
            var nodosPorClave = definicion.Nodos.ToDictionary(n => n.Clave, StringComparer.OrdinalIgnoreCase);
            var visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var cola = new Queue<string>();

            cola.Enqueue(definicion.NodoInicioClave);
            visitados.Add(definicion.NodoInicioClave);

            while (cola.Count > 0)
            {
                var actual = cola.Dequeue();
                foreach (var destino in ObtenerDestinos(nodosPorClave[actual]))
                {
                    if (!clavesNodos.Contains(destino) || visitados.Contains(destino))
                        continue;

                    visitados.Add(destino);
                    cola.Enqueue(destino);
                }
            }

            foreach (var clave in clavesNodos.Where(c => !visitados.Contains(c)))
            {
                resultado.AgregarError(
                    "nodo.huerfano",
                    $"El nodo '{clave}' no es alcanzable desde el nodo de inicio.",
                    clave,
                    $"nodos/{clave}");
            }
        }

        private static IEnumerable<string> ObtenerDestinos(DefinicionNodoDto nodo)
        {
            switch (nodo)
            {
                case NodoSingleChoiceDefinicionDto singleChoice:
                    return singleChoice.Opciones
                        .Where(o => !string.IsNullOrWhiteSpace(o.NodoDestinoClave))
                        .Select(o => o.NodoDestinoClave);

                case NodoMultiChoiceDefinicionDto multiChoice:
                    return FiltrarVacios(multiChoice.NodoSiguienteClave);

                case NodoNumericInputDefinicionDto numericInput:
                    return FiltrarVacios(numericInput.NodoSiguienteClave);

                case NodoDateInputDefinicionDto dateInput:
                    return FiltrarVacios(dateInput.NodoSiguienteClave);

                case NodoBooleanDefinicionDto booleanNode:
                    return FiltrarVacios(booleanNode.NodoDestinoVerdaderoClave, booleanNode.NodoDestinoFalsoClave);

                case NodoTextInputDefinicionDto textInput:
                    return FiltrarVacios(textInput.NodoSiguienteClave);

                case NodoResultDefinicionDto resultNode:
                    return ObtenerDestinoAccion(resultNode.Accion);

                case NodoInfoDefinicionDto infoNode:
                    return ObtenerDestinoAccion(infoNode.Accion);

                case NodoAlertDefinicionDto alertNode:
                    return ObtenerDestinoAccion(alertNode.Accion);

                case NodoDecisionDefinicionDto decisionNode:
                    return decisionNode.Reglas
                        .Select(r => r.NodoDestinoClave)
                        .Concat(FiltrarVacios(decisionNode.NodoDestinoPorDefectoClave))
                        .Where(d => !string.IsNullOrWhiteSpace(d));

                case NodoComputedDefinicionDto computedNode:
                    return FiltrarVacios(computedNode.NodoSiguienteClave);

                default:
                    return Enumerable.Empty<string>();
            }
        }

        private static IEnumerable<string> ObtenerDestinoAccion(AccionNodoDto accion)
        {
            if (accion == null || accion.Accion != AccionesNodoMotorAlgoritmos.Next)
                return Enumerable.Empty<string>();

            return FiltrarVacios(accion.NodoDestinoClave);
        }

        private static IEnumerable<string> FiltrarVacios(params string[] claves)
        {
            return claves.Where(c => !string.IsNullOrWhiteSpace(c));
        }
    }
}
