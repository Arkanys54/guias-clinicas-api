namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public static class AlgoritmosClinicosEjemplos
    {
        public static DefinicionAlgoritmoDto CrearVvc()
        {
            return new DefinicionAlgoritmoDto
            {
                Clave = "vvc-clasificacion-tratamiento",
                Nombre = "VVC Clasificacion y Tratamiento",
                Descripcion = "Ejemplo base de algoritmo clinico para vulvovaginitis candidiasica.",
                VersionClave = "v1",
                NumeroVersion = 1,
                Estado = EstadosDefinicionAlgoritmoMotor.Publicado,
                CategoriaClave = "ginecologia",
                EvidenciaRef = "Guia VVC de referencia institucional",
                NodoInicioClave = "triage_vvc",
                Nodos =
                {
                    new NodoSingleChoiceDefinicionDto
                    {
                        Clave = "triage_vvc",
                        Nombre = "Triage inicial",
                        TituloPregunta = "La presentacion clinica sugiere vulvovaginitis candidiasica?",
                        TextoAyuda = "Selecciona la opcion que mejor describa la sospecha clinica.",
                        Opciones =
                        {
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "si",
                                Etiqueta = "Si",
                                Descripcion = "La sospecha clinica es alta.",
                                Color = "#0F766E",
                                NodoDestinoClave = "confirmacion_diagnostica"
                            },
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "duda",
                                Etiqueta = "No estoy seguro",
                                Descripcion = "Se requiere confirmar con hallazgos adicionales.",
                                Color = "#B45309",
                                NodoDestinoClave = "confirmacion_diagnostica"
                            },
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "no",
                                Etiqueta = "No",
                                Descripcion = "El cuadro no es compatible con VVC.",
                                Color = "#BE123C",
                                NodoDestinoClave = "no_vvc"
                            }
                        }
                    },
                    new NodoSingleChoiceDefinicionDto
                    {
                        Clave = "confirmacion_diagnostica",
                        Nombre = "Confirmacion diagnostica",
                        TituloPregunta = "Cual es el principal soporte diagnostico?",
                        TextoAyuda = "Selecciona la evidencia disponible en este momento.",
                        Opciones =
                        {
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "clinica_tipica",
                                Etiqueta = "Clinica tipica",
                                Descripcion = "Sintomas y signos compatibles sin prueba de laboratorio.",
                                NodoDestinoClave = "factores_complicacion"
                            },
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "microscopia",
                                Etiqueta = "Microscopia positiva",
                                Descripcion = "Se observaron levaduras o pseudohifas.",
                                NodoDestinoClave = "factores_complicacion"
                            },
                            new OpcionNodoDefinicionDto
                            {
                                Valor = "cultivo_pos",
                                Etiqueta = "Cultivo positivo",
                                Descripcion = "Existe confirmacion microbiologica.",
                                NodoDestinoClave = "factores_complicacion"
                            }
                        }
                    },
                    new NodoMultiChoiceDefinicionDto
                    {
                        Clave = "factores_complicacion",
                        Nombre = "Factores de complicacion",
                        TituloPregunta = "Marca los factores presentes",
                        TextoAyuda = "Si no hay ninguno, puedes continuar sin seleccionar opciones.",
                        PermiteSinSeleccion = true,
                        NodoSiguienteClave = "calcular_contexto_vvc",
                        Opciones =
                        {
                            new OpcionNodoDefinicionDto { Valor = "recurrente", Etiqueta = "VVC recurrente" },
                            new OpcionNodoDefinicionDto { Valor = "embarazo", Etiqueta = "Embarazo" },
                            new OpcionNodoDefinicionDto { Valor = "nonalbicans", Etiqueta = "Sospecha de candida no albicans" },
                            new OpcionNodoDefinicionDto { Valor = "inmunosupresion", Etiqueta = "Inmunosupresion" },
                            new OpcionNodoDefinicionDto { Valor = "falla_azoles", Etiqueta = "Falla previa a azoles" }
                        }
                    },
                    new NodoComputedDefinicionDto
                    {
                        Clave = "calcular_contexto_vvc",
                        Nombre = "Calcular contexto clinico",
                        NodoSiguienteClave = "decision_clasificacion",
                        Asignaciones =
                        {
                            new AsignacionContextoDefinicionDto
                            {
                                NombreVariable = "es_complicada",
                                Tipo = "boolean",
                                Valor = "true",
                                Descripcion = "Determina si el caso debe manejarse como VVC complicada.",
                                Condicion = new GrupoCondicionDto
                                {
                                    Operador = OperadoresCondicionMotorAlgoritmos.Or,
                                    Condiciones =
                                    {
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "recurrente" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "embarazo" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "nonalbicans" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "inmunosupresion" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "falla_azoles" }
                                    }
                                }
                            },
                            new AsignacionContextoDefinicionDto
                            {
                                NombreVariable = "requiere_cultivo",
                                Tipo = "boolean",
                                Valor = "true",
                                Descripcion = "Sugiere cuando conviene cultivo o sensibilidad.",
                                Condicion = new GrupoCondicionDto
                                {
                                    Operador = OperadoresCondicionMotorAlgoritmos.Or,
                                    Condiciones =
                                    {
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "recurrente" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "nonalbicans" },
                                        new PredicadoCondicionDto { Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes, NodoClave = "factores_complicacion", Valor = "falla_azoles" }
                                    }
                                }
                            }
                        }
                    },
                    new NodoDecisionDefinicionDto
                    {
                        Clave = "decision_clasificacion",
                        Nombre = "Clasificacion automatica",
                        NodoDestinoPorDefectoClave = "resultado_no_complicada",
                        Reglas =
                        {
                            new ReglaDecisionDefinicionDto
                            {
                                Prioridad = 1,
                                Descripcion = "Si el contexto marca caso complicado, ir al manejo complicado.",
                                NodoDestinoClave = "resultado_complicada",
                                Condicion = new PredicadoCondicionDto
                                {
                                    Operacion = OperacionesPredicadoMotorAlgoritmos.ContextEquals,
                                    VariableContexto = "es_complicada",
                                    Valor = "true"
                                }
                            }
                        }
                    },
                    new NodoInfoDefinicionDto
                    {
                        Clave = "no_vvc",
                        Nombre = "No compatible con VVC",
                        EsTerminal = true,
                        Titulo = "Cuadro no compatible con VVC",
                        Subtitulo = "Considera otras causas de vaginitis o vulvovaginitis.",
                        Bloques =
                        {
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Texto, Contenido = "Revalora diagnosticos diferenciales como vaginosis bacteriana, tricomoniasis, dermatitis o ITS." },
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Bala, Contenido = "Solicita estudios complementarios si persiste la duda." }
                        },
                        Accion = new AccionNodoDto
                        {
                            Etiqueta = "Finalizar",
                            Accion = AccionesNodoMotorAlgoritmos.Finish
                        }
                    },
                    new NodoResultDefinicionDto
                    {
                        Clave = "resultado_no_complicada",
                        Nombre = "Tratamiento VVC no complicada",
                        Titulo = "VVC no complicada",
                        Subtitulo = "Tratamiento empirico o dirigido segun disponibilidad.",
                        Bloques =
                        {
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Titulo, Contenido = "Manejo sugerido" },
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Tratamiento, Contenido = "Considera azol topico o fluconazol dosis unica si no hay contraindicaciones." },
                            new BloqueContenidoDefinicionDto
                            {
                                Tipo = TiposBloqueContenidoMotorAlgoritmos.Alerta,
                                Contenido = "Evita fluconazol sistemico en embarazo sin validacion local.",
                                Condicion = new PredicadoCondicionDto
                                {
                                    Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes,
                                    NodoClave = "factores_complicacion",
                                    Valor = "embarazo"
                                }
                            }
                        },
                        Accion = new AccionNodoDto
                        {
                            Etiqueta = "Ver cultivo y seguimiento",
                            Accion = AccionesNodoMotorAlgoritmos.Next,
                            NodoDestinoClave = "cultivo_y_seguimiento"
                        }
                    },
                    new NodoResultDefinicionDto
                    {
                        Clave = "resultado_complicada",
                        Nombre = "Tratamiento VVC complicada",
                        Titulo = "VVC complicada",
                        Subtitulo = "Se recomienda manejo escalado y reevaluacion.",
                        Bloques =
                        {
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Titulo, Contenido = "Manejo sugerido" },
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Tratamiento, Contenido = "Individualiza tratamiento segun embarazo, recurrencia, respuesta previa y sospecha microbiologica." },
                            new BloqueContenidoDefinicionDto
                            {
                                Tipo = TiposBloqueContenidoMotorAlgoritmos.Bala,
                                Contenido = "Si hay recurrencia, considera esquema extendido y plan de mantenimiento.",
                                Condicion = new PredicadoCondicionDto
                                {
                                    Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes,
                                    NodoClave = "factores_complicacion",
                                    Valor = "recurrente"
                                }
                            },
                            new BloqueContenidoDefinicionDto
                            {
                                Tipo = TiposBloqueContenidoMotorAlgoritmos.Bala,
                                Contenido = "Si sospechas candida no albicans, prioriza confirmacion microbiologica.",
                                Condicion = new PredicadoCondicionDto
                                {
                                    Operacion = OperacionesPredicadoMotorAlgoritmos.ResponseIncludes,
                                    NodoClave = "factores_complicacion",
                                    Valor = "nonalbicans"
                                }
                            }
                        },
                        Accion = new AccionNodoDto
                        {
                            Etiqueta = "Ver cultivo y seguimiento",
                            Accion = AccionesNodoMotorAlgoritmos.Next,
                            NodoDestinoClave = "cultivo_y_seguimiento"
                        }
                    },
                    new NodoResultDefinicionDto
                    {
                        Clave = "cultivo_y_seguimiento",
                        Nombre = "Cultivo y seguimiento",
                        EsTerminal = true,
                        Titulo = "Cultivo, sensibilidad y seguimiento",
                        Subtitulo = "Paso final del algoritmo de ejemplo.",
                        Bloques =
                        {
                            new BloqueContenidoDefinicionDto { Tipo = TiposBloqueContenidoMotorAlgoritmos.Texto, Contenido = "Considera cultivo cuando la evolucion sea atipica, recurrente o refractaria." },
                            new BloqueContenidoDefinicionDto
                            {
                                Tipo = TiposBloqueContenidoMotorAlgoritmos.Alerta,
                                Contenido = "La sensibilidad antifungica puede orientar cambios de terapia.",
                                Condicion = new PredicadoCondicionDto
                                {
                                    Operacion = OperacionesPredicadoMotorAlgoritmos.ContextEquals,
                                    VariableContexto = "requiere_cultivo",
                                    Valor = "true"
                                }
                            }
                        },
                        Accion = new AccionNodoDto
                        {
                            Etiqueta = "Finalizar",
                            Accion = AccionesNodoMotorAlgoritmos.Finish
                        }
                    }
                }
            };
        }
    }
}
