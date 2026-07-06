using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;
using GuiasClinicasAPI.DTOs.Assistant;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Services
{
    public interface IAssistantService
    {
        Task<AssistantResponseDto> ProcesarConsultaAsync(AssistantQueryRequestDto request, int? usuarioId = null);
        Task<AssistantIntentResultDto> ClasificarIntentAsync(AssistantClassifyIntentRequestDto request);
        Task<AssistantResponseDto> ExplicarNodoAsync(AssistantExplainNodeRequestDto request, int? usuarioId = null);
        Task<List<AssistantSuggestionDto>> ObtenerSugerenciasAsync(string texto, int limite = 8);
        AssistantProviderStatusDto ObtenerEstadoProveedor();
    }

    public class AssistantService : IAssistantService
    {
        private readonly AppDbContext _context;
        private readonly IBuscadorService _buscadorService;
        private readonly IAlgoritmoPersistenciaService _persistenciaService;
        private readonly IAssistantLlmService? _llmService;
        private static readonly Regex EmailRegex = new(
            @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex LongNumberRegex = new(
            @"\b\d{6,}\b",
            RegexOptions.Compiled);
        private static readonly Regex DateRegex = new(
            @"\b\d{1,2}[/-]\d{1,2}[/-]\d{2,4}\b",
            RegexOptions.Compiled);
        private static readonly Regex SensitiveLabelRegex = new(
            @"\b(documento|cedula|cédula|historia clínica|historia clinica|telefono|teléfono|correo|email)\b\s*[:#=-]?\s*[\p{L}\d]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public AssistantService(
            AppDbContext context,
            IBuscadorService buscadorService,
            IAlgoritmoPersistenciaService persistenciaService,
            IAssistantLlmService? llmService = null)
        {
            _context = context;
            _buscadorService = buscadorService;
            _persistenciaService = persistenciaService;
            _llmService = llmService;
        }

        public async Task<AssistantResponseDto> ProcesarConsultaAsync(AssistantQueryRequestDto request, int? usuarioId = null)
        {
            var mensaje = (request.Mensaje ?? string.Empty).Trim();
            var esSolicitudListado = EsSolicitudDeListadoAlgoritmos(mensaje);
            var intent = await ClasificarIntentAsync(new AssistantClassifyIntentRequestDto
            {
                Mensaje = mensaje,
                AlgoritmoId = request.AlgoritmoId,
                NodoClave = request.NodoClave
            });

            var respuesta = new AssistantResponseDto
            {
                MensajeUsuario = mensaje,
                Intent = intent.Intent
            };

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                respuesta.Message = "Necesito una consulta para poder ayudarte. Puedes preguntarme por un hallazgo, una recomendación o pedir que abra un algoritmo.";
                respuesta.Advertencias.Add("La consulta llegó vacía.");
                return respuesta;
            }

            BusquedaResultadoDto? hallazgo = null;
            if (DebeBuscarHallazgo(intent.Intent, mensaje, esSolicitudListado))
            {
                hallazgo = await _buscadorService.BuscarHallazgoYRecomendacionesAsync(mensaje);
            }

            var limiteAlgoritmos = esSolicitudListado
                ? Math.Max(request.LimiteContexto, 12)
                : request.LimiteContexto;

            var algoritmos = await BuscarAlgoritmosRelacionadosAsync(
                mensaje,
                request.CategoriaClave,
                limiteAlgoritmos,
                incluirTodos: esSolicitudListado);
            var contextoNodo = await ConstruirContextoNodoAsync(request.AlgoritmoId, request.NodoClave);

            if (contextoNodo != null)
            {
                respuesta.NodeContext = contextoNodo;
                respuesta.Citations.Add(new AssistantCitationDto
                {
                    TipoFuente = "nodo",
                    IdFuente = request.AlgoritmoId,
                    Titulo = $"{contextoNodo.AlgoritmoNombre} · {contextoNodo.TituloVisible}",
                    Descripcion = contextoNodo.Resumen,
                    Referencia = contextoNodo.NodoClave,
                    Prioridad = 100
                });
            }

            if (hallazgo != null)
            {
                respuesta.TieneContexto = true;
                respuesta.Citations.AddRange(ConvertirHallazgoEnCitas(hallazgo));
            }

            if (DebeAgregarCitasAlgoritmo(intent.Intent, esSolicitudListado, hallazgo, contextoNodo) && algoritmos.Count > 0)
            {
                respuesta.Citations.AddRange(algoritmos
                    .Take(esSolicitudListado ? 6 : 1)
                    .Select(a => new AssistantCitationDto
                {
                    TipoFuente = "algoritmo",
                    IdFuente = a.Id,
                    Titulo = a.Nombre,
                    Descripcion = string.IsNullOrWhiteSpace(a.Descripcion)
                        ? $"Categoría: {a.CategoriaNombre}"
                        : a.Descripcion!,
                    Referencia = a.Clave,
                    Evidencia = a.EvidenciaRef,
                    Prioridad = a.Relevancia
                }));
            }

            respuesta.TieneContexto = respuesta.Citations.Count > 0;
            respuesta.Actions = ConstruirAcciones(mensaje, intent.Intent, hallazgo, algoritmos, contextoNodo, esSolicitudListado);
            respuesta.Message = ConstruirMensaje(intent, hallazgo, algoritmos, contextoNodo, mensaje, esSolicitudListado);

            if (!respuesta.TieneContexto)
            {
                respuesta.Advertencias.Add("No encontré suficiente contexto estructurado en la base actual para responder con seguridad.");
                respuesta.Actions.Add(new AssistantActionDto
                {
                    Type = AssistantActionTypes.OpenSearch,
                    Label = "Buscar hallazgos",
                    SearchTerm = mensaje,
                    Route = "/guias/buscador"
                });
            }

            await EnriquecerConLlmAsync(respuesta, intent.Intent, cancellationToken: CancellationToken.None);

            return respuesta;
        }

        public Task<AssistantIntentResultDto> ClasificarIntentAsync(AssistantClassifyIntentRequestDto request)
        {
            var texto = Normalizar(request.Mensaje);
            var intent = new AssistantIntentResultDto();

            if (request.AlgoritmoId.HasValue && !string.IsNullOrWhiteSpace(request.NodoClave))
            {
                intent.Intent = AssistantIntentTypes.Explain;
                intent.Razon = "La consulta llega dentro de un algoritmo y de un nodo concreto.";
                intent.Confianza = "alta";
                return Task.FromResult(intent);
            }

            if (ContieneAlguno(texto, "abre", "abrir", "algoritmo", "flujo", "lleva", "ir a", "mostrar algoritmo"))
            {
                intent.Intent = AssistantIntentTypes.Navigate;
                intent.Razon = "El texto sugiere navegación o apertura de un algoritmo.";
                intent.Confianza = "alta";
                return Task.FromResult(intent);
            }

            if (ContieneAlguno(texto, "explica", "que significa", "qué significa", "por que", "por qué", "interpreta", "paso"))
            {
                intent.Intent = AssistantIntentTypes.Explain;
                intent.Razon = "El usuario pide interpretación o explicación.";
                intent.Confianza = "media";
                return Task.FromResult(intent);
            }

            intent.Intent = AssistantIntentTypes.Search;
            intent.Razon = "La consulta parece una búsqueda clínica general.";
            intent.Confianza = "media";
            return Task.FromResult(intent);
        }

        public async Task<AssistantResponseDto> ExplicarNodoAsync(AssistantExplainNodeRequestDto request, int? usuarioId = null)
        {
            var contextoNodo = await ConstruirContextoNodoAsync(request.AlgoritmoId, request.NodoClave);
            if (contextoNodo == null)
            {
                return new AssistantResponseDto
                {
                    MensajeUsuario = request.Pregunta ?? string.Empty,
                    Intent = AssistantIntentTypes.Explain,
                    Message = "No encontré ese nodo en la versión publicada del algoritmo.",
                    Advertencias = new List<string> { "Nodo o algoritmo no disponible." }
                };
            }

            var respuesta = new AssistantResponseDto
            {
                MensajeUsuario = request.Pregunta ?? contextoNodo.TituloVisible,
                Intent = AssistantIntentTypes.Explain,
                TieneContexto = true,
                NodeContext = contextoNodo,
                Message = contextoNodo.Resumen,
                Citations = new List<AssistantCitationDto>
                {
                    new AssistantCitationDto
                    {
                        TipoFuente = "nodo",
                        IdFuente = request.AlgoritmoId,
                        Titulo = $"{contextoNodo.AlgoritmoNombre} · {contextoNodo.TituloVisible}",
                        Descripcion = contextoNodo.Resumen,
                        Referencia = contextoNodo.NodoClave,
                        Prioridad = 100
                    }
                },
                Actions = new List<AssistantActionDto>
                {
                    new AssistantActionDto
                    {
                        Type = AssistantActionTypes.OpenAlgorithm,
                        Label = "Abrir algoritmo",
                        AlgorithmId = request.AlgoritmoId,
                        NodoClave = request.NodoClave,
                        Route = $"/algoritmos/{request.AlgoritmoId}"
                    }
                }
            };

            await EnriquecerConLlmAsync(respuesta, AssistantIntentTypes.Explain, CancellationToken.None);
            return respuesta;
        }

        public async Task<List<AssistantSuggestionDto>> ObtenerSugerenciasAsync(string texto, int limite = 8)
        {
            var sugerencias = new List<AssistantSuggestionDto>();
            var termino = (texto ?? string.Empty).Trim();
            if (termino.Length < 2)
                return sugerencias;

            var sugerenciasHallazgos = await _buscadorService.ObtenerSugerenciasAsync(termino, Math.Min(limite, 5));
            sugerencias.AddRange(sugerenciasHallazgos.Select(s => new AssistantSuggestionDto
            {
                Tipo = "hallazgo",
                Texto = s.HallazgoNombre,
                Descripcion = s.HallazgoDescripcionResumida,
                Valor = s.HallazgoNombre
            }));

            var algoritmos = await BuscarAlgoritmosRelacionadosAsync(termino, null, Math.Min(limite, 5));
            sugerencias.AddRange(algoritmos.Select(a => new AssistantSuggestionDto
            {
                Tipo = "algoritmo",
                Texto = a.Nombre,
                Descripcion = string.IsNullOrWhiteSpace(a.Descripcion)
                    ? $"Categoría: {a.CategoriaNombre}"
                    : a.Descripcion!,
                AlgoritmoId = a.Id,
                Valor = a.Clave
            }));

            return sugerencias
                .GroupBy(s => $"{s.Tipo}:{s.Texto}", StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(limite)
                .ToList();
        }

        public AssistantProviderStatusDto ObtenerEstadoProveedor()
        {
            return new AssistantProviderStatusDto
            {
                Provider = _llmService?.ObtenerProveedor() ?? "gemini",
                Model = _llmService?.ObtenerModelo(),
                Habilitado = _llmService?.EstaHabilitado() ?? false,
                Configurado = _llmService?.EstaConfigurado() ?? false,
                ModoOperacion = _llmService?.EstaConfigurado() == true
                    ? "llm_con_fallback_local"
                    : "fallback_local"
            };
        }

        private async Task EnriquecerConLlmAsync(
            AssistantResponseDto respuesta,
            string intentSugerido,
            CancellationToken cancellationToken)
        {
            if (_llmService?.EstaConfigurado() != true)
                return;

            if (ContieneDatosSensiblesParaLlm(respuesta.MensajeUsuario))
            {
                respuesta.Advertencias.Add("Se omitió el proveedor LLM externo por protección de datos sensibles.");
                respuesta.Provider = "local";
                respuesta.Model = null;
                respuesta.FueGeneradoPorLlm = false;
                return;
            }

            try
            {
                var resultado = await _llmService.GenerarRespuestaAsync(new AssistantLlmInputDto
                {
                    MensajeUsuario = respuesta.MensajeUsuario,
                    IntentSugerido = intentSugerido,
                    TieneContexto = respuesta.TieneContexto,
                    NodeContext = respuesta.NodeContext,
                    Citations = respuesta.Citations,
                    Actions = respuesta.Actions
                }, cancellationToken);

                if (resultado == null || string.IsNullOrWhiteSpace(resultado.Message))
                    return;

                respuesta.Message = resultado.Message;
                respuesta.Provider = resultado.Provider;
                respuesta.Model = resultado.Model;
                respuesta.FueGeneradoPorLlm = true;

                if (resultado.Intent == AssistantIntentTypes.Search ||
                    resultado.Intent == AssistantIntentTypes.Navigate ||
                    resultado.Intent == AssistantIntentTypes.Explain)
                {
                    respuesta.Intent = resultado.Intent;
                }

                foreach (var advertencia in resultado.Advertencias.Where(a => !string.IsNullOrWhiteSpace(a)))
                {
                    if (!respuesta.Advertencias.Contains(advertencia, StringComparer.OrdinalIgnoreCase))
                        respuesta.Advertencias.Add(advertencia);
                }

                if (!string.IsNullOrWhiteSpace(resultado.PrimaryActionType))
                {
                    var accionPrincipal = respuesta.Actions.FirstOrDefault(a =>
                        string.Equals(a.Type, resultado.PrimaryActionType, StringComparison.OrdinalIgnoreCase));

                    if (accionPrincipal != null)
                    {
                        respuesta.Actions = respuesta.Actions
                            .OrderByDescending(a => ReferenceEquals(a, accionPrincipal))
                            .ThenBy(a => a.Label)
                            .ToList();
                    }
                }
            }
            catch (Exception)
            {
                respuesta.Advertencias.Add("No se pudo usar el proveedor LLM configurado y se respondió con el motor local.");
                respuesta.Provider = "local";
                respuesta.Model = null;
                respuesta.FueGeneradoPorLlm = false;
            }
        }

        private static bool ContieneDatosSensiblesParaLlm(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            return EmailRegex.IsMatch(texto)
                || LongNumberRegex.IsMatch(texto)
                || DateRegex.IsMatch(texto)
                || SensitiveLabelRegex.IsMatch(texto);
        }

        private async Task<List<AssistantAlgorithmCandidate>> BuscarAlgoritmosRelacionadosAsync(
            string termino,
            string? categoriaClave,
            int limite,
            bool incluirTodos = false)
        {
            var limiteSeguro = limite <= 0 ? 5 : Math.Min(limite, 20);
            var terminos = Tokenizar(termino);
            var conceptosConsulta = DetectarConceptosClinicos(termino);

            var algoritmos = await _context.Algoritmos
                .AsNoTracking()
                .Include(a => a.Categoria)
                .Include(a => a.Versiones)
                .Where(a => a.Activo)
                .ToListAsync();

            return algoritmos
                .Select(a => ConstruirCandidatoAlgoritmo(a, terminos, conceptosConsulta, incluirTodos))
                .Where(a => a != null)
                .Where(a =>
                    string.IsNullOrWhiteSpace(categoriaClave) ||
                    string.Equals(a!.CategoriaClave, categoriaClave, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a!.Relevancia)
                .Take(limiteSeguro)
                .Cast<AssistantAlgorithmCandidate>()
                .ToList();
        }

        private AssistantAlgorithmCandidate? ConstruirCandidatoAlgoritmo(
            Models.Algoritmos algoritmo,
            IReadOnlyList<string> terminos,
            IReadOnlyCollection<string> conceptosConsulta,
            bool incluirTodos)
        {
            var versionPublicada = algoritmo.Versiones
                .Where(v => string.Equals(v.Estado, EstadosDefinicionAlgoritmoMotor.Publicado, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(v => v.NumeroVersion)
                .ThenByDescending(v => v.FechaEstado)
                .FirstOrDefault();

            if (versionPublicada == null)
                return null;

            var metadataAlgoritmo = LeerMetadataAlgoritmo(algoritmo.Descripcion);
            var metadataVersion = LeerMetadataVersion(versionPublicada.NotasCambio);
            var descripcion = metadataAlgoritmo?.Descripcion ?? algoritmo.Descripcion ?? string.Empty;
            var categoria = metadataAlgoritmo?.CategoriaClave ?? algoritmo.Categoria?.Nombre ?? string.Empty;
            var textoReferencia = string.Join(" ", new[]
            {
                algoritmo.Nombre,
                descripcion,
                categoria,
                metadataAlgoritmo?.Clave ?? string.Empty
            });
            var conceptosAlgoritmo = DetectarConceptosClinicos(textoReferencia);

            var score = CalcularRelevanciaTexto(algoritmo.Nombre, terminos) * 4
                + CalcularRelevanciaTexto(descripcion, terminos) * 2
                + CalcularRelevanciaTexto(categoria, terminos)
                + CalcularRelevanciaPorConceptos(conceptosConsulta, conceptosAlgoritmo);

            if (!incluirTodos && terminos.Count > 0 && score <= 0)
                return null;

            return new AssistantAlgorithmCandidate
            {
                Id = algoritmo.Id,
                VersionId = versionPublicada.Id,
                Clave = string.IsNullOrWhiteSpace(metadataAlgoritmo?.Clave)
                    ? Slugify(algoritmo.Nombre)
                    : metadataAlgoritmo!.Clave,
                Nombre = algoritmo.Nombre,
                Descripcion = descripcion,
                CategoriaClave = categoria,
                CategoriaNombre = algoritmo.Categoria?.Nombre ?? string.Empty,
                VersionClave = string.IsNullOrWhiteSpace(metadataVersion?.VersionClave)
                    ? $"v{versionPublicada.NumeroVersion}"
                    : metadataVersion!.VersionClave,
                EvidenciaRef = metadataAlgoritmo?.EvidenciaRef ?? algoritmo.EvidenciaRef,
                Relevancia = score <= 0 ? 1 : score,
                Conceptos = conceptosAlgoritmo.ToList()
            };
        }

        private static List<AssistantCitationDto> ConvertirHallazgoEnCitas(BusquedaResultadoDto hallazgo)
        {
            var citas = new List<AssistantCitationDto>
            {
                new AssistantCitationDto
                {
                    TipoFuente = "hallazgo",
                    IdFuente = hallazgo.HallazgoId,
                    Titulo = hallazgo.HallazgoNombre,
                    Descripcion = hallazgo.HallazgoDescripcion ?? string.Empty,
                    Referencia = $"hallazgo:{hallazgo.HallazgoId}",
                    Prioridad = 100
                }
            };

            citas.AddRange(hallazgo.Recomendaciones
                .OrderByDescending(r => r.Prioridad)
                .Take(3)
                .Select(r => new AssistantCitationDto
                {
                    TipoFuente = "recomendacion",
                    IdFuente = r.RecomendacionId,
                    Titulo = r.Titulo,
                    Descripcion = r.Texto,
                    Referencia = r.GuiaClinica?.Titulo ?? string.Empty,
                    Evidencia = r.GuiaClinica?.NivelEvidencia,
                    Prioridad = r.Prioridad
                }));

            return citas;
        }

        private List<AssistantActionDto> ConstruirAcciones(
            string mensaje,
            string intent,
            BusquedaResultadoDto? hallazgo,
            List<AssistantAlgorithmCandidate> algoritmos,
            AssistantNodeContextDto? contextoNodo,
            bool esSolicitudListado)
        {
            var acciones = new List<AssistantActionDto>();

            if (contextoNodo != null)
            {
                acciones.Add(new AssistantActionDto
                {
                    Type = AssistantActionTypes.ExplainNode,
                    Label = "Explicar este paso",
                    AlgorithmId = contextoNodo.AlgoritmoId,
                    NodoClave = contextoNodo.NodoClave,
                    Route = $"/algoritmos/{contextoNodo.AlgoritmoId}"
                });

                acciones.Add(new AssistantActionDto
                {
                    Type = AssistantActionTypes.OpenAlgorithm,
                    Label = "Abrir algoritmo",
                    AlgorithmId = contextoNodo.AlgoritmoId,
                    NodoClave = contextoNodo.NodoClave,
                    Route = $"/algoritmos/{contextoNodo.AlgoritmoId}"
                });
            }

            if (esSolicitudListado)
            {
                acciones.Add(new AssistantActionDto
                {
                    Type = AssistantActionTypes.OpenAlgorithmsCatalog,
                    Label = "Ver algoritmos",
                    Route = "/algoritmos"
                });
            }
            else
            {
                var debeAbrirAlgoritmo = intent == AssistantIntentTypes.Navigate ||
                    (hallazgo == null && algoritmos.Count > 0 && EsConsultaPasoAPaso(mensaje));

                if (debeAbrirAlgoritmo && algoritmos.Count > 0)
                {
                    var principal = algoritmos[0];
                    acciones.Add(new AssistantActionDto
                    {
                        Type = AssistantActionTypes.OpenAlgorithm,
                        Label = $"Abrir {principal.Nombre}",
                        AlgorithmId = principal.Id,
                        VersionId = principal.VersionId,
                        AlgorithmKey = principal.Clave,
                        Route = $"/algoritmos/{principal.Id}"
                    });
                }

                if (DebeOfrecerBuscarEnGuias(mensaje, intent, hallazgo))
                {
                    acciones.Add(new AssistantActionDto
                    {
                        Type = AssistantActionTypes.OpenSearch,
                        Label = "Buscar en guías",
                        SearchTerm = mensaje,
                        Route = "/guias/buscador"
                    });
                }

                if (DebeOfrecerCatalogo(intent, mensaje, algoritmos))
                {
                    acciones.Add(new AssistantActionDto
                    {
                        Type = AssistantActionTypes.OpenAlgorithmsCatalog,
                        Label = "Ver algoritmos",
                        Route = "/algoritmos"
                    });
                }
            }

            return acciones
                .GroupBy(a => $"{a.Type}:{a.AlgorithmId}:{a.NodoClave}:{a.SearchTerm}", StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
        }

        private static string ConstruirMensaje(
            AssistantIntentResultDto intent,
            BusquedaResultadoDto? hallazgo,
            List<AssistantAlgorithmCandidate> algoritmos,
            AssistantNodeContextDto? contextoNodo,
            string mensajeUsuario,
            bool esSolicitudListado)
        {
            if (contextoNodo != null)
            {
                return contextoNodo.Resumen;
            }

            if (esSolicitudListado)
            {
                if (algoritmos.Count == 0)
                    return "No encontré algoritmos publicados disponibles en este momento.";

                var nombres = algoritmos
                    .Take(6)
                    .Select(a => a.Nombre)
                    .ToList();

                return $"Aquí tienes los algoritmos publicados disponibles: {string.Join(", ", nombres)}.";
            }

            if (hallazgo != null)
            {
                return ConstruirMensajeHallazgo(hallazgo, mensajeUsuario);
            }

            if (algoritmos.Count > 0)
            {
                var principal = algoritmos[0];
                if (intent.Intent == AssistantIntentTypes.Navigate)
                {
                    return $"Encontré un algoritmo que encaja con tu consulta: \"{principal.Nombre}\". Puedo llevarte directo a ese flujo.";
                }

                return $"No encontré una recomendación estructurada directa, pero sí un algoritmo relacionado: \"{principal.Nombre}\".";
            }

            return "Con la estructura actual de la base no encontré suficiente contexto clínico para responder con seguridad. Puedo ayudarte a buscar un hallazgo o abrir el catálogo de algoritmos.";
        }

        private async Task<AssistantNodeContextDto?> ConstruirContextoNodoAsync(int? algoritmoId, string? nodoClave)
        {
            if (!algoritmoId.HasValue || string.IsNullOrWhiteSpace(nodoClave))
                return null;

            var versionId = await _context.VersionesAlgoritmo
                .AsNoTracking()
                .Where(v =>
                    v.AlgoritmoId == algoritmoId.Value &&
                    v.Algoritmo.Activo &&
                    v.Estado == EstadosDefinicionAlgoritmoMotor.Publicado)
                .OrderByDescending(v => v.NumeroVersion)
                .ThenByDescending(v => v.FechaEstado)
                .Select(v => v.Id)
                .FirstOrDefaultAsync();

            if (versionId == 0)
                return null;

            var definicion = await _persistenciaService.ReconstruirVersionAsync(versionId);
            if (definicion == null)
                return null;

            var nodo = definicion.Nodos.FirstOrDefault(n =>
                string.Equals(n.Clave, nodoClave, StringComparison.OrdinalIgnoreCase));
            if (nodo == null)
                return null;

            return new AssistantNodeContextDto
            {
                AlgoritmoId = algoritmoId.Value,
                AlgoritmoNombre = definicion.Nombre,
                NodoClave = nodo.Clave,
                NodoTipo = nodo.Tipo,
                TituloVisible = ObtenerTituloNodo(nodo),
                Resumen = ConstruirResumenNodo(nodo)
            };
        }

        private static string ObtenerTituloNodo(DefinicionNodoDto nodo)
        {
            return nodo switch
            {
                NodoSingleChoiceDefinicionDto n => n.TituloPregunta,
                NodoMultiChoiceDefinicionDto n => n.TituloPregunta,
                NodoNumericInputDefinicionDto n => n.TituloPregunta,
                NodoDateInputDefinicionDto n => n.TituloPregunta,
                NodoBooleanDefinicionDto n => n.TituloPregunta,
                NodoTextInputDefinicionDto n => n.TituloPregunta,
                NodoInfoDefinicionDto n => n.Titulo,
                NodoResultDefinicionDto n => n.Titulo,
                NodoAlertDefinicionDto n => n.Titulo,
                _ => nodo.Nombre
            };
        }

        private static string ConstruirResumenNodo(DefinicionNodoDto nodo)
        {
            return nodo switch
            {
                NodoSingleChoiceDefinicionDto n => $"Este nodo solicita una selección única. Pregunta visible: \"{n.TituloPregunta}\". Opciones disponibles: {FormatearOpciones(n.Opciones.Select(o => o.Etiqueta))}.",
                NodoMultiChoiceDefinicionDto n => $"Este nodo permite múltiples selecciones. Pregunta visible: \"{n.TituloPregunta}\". Opciones disponibles: {FormatearOpciones(n.Opciones.Select(o => o.Etiqueta))}.",
                NodoNumericInputDefinicionDto n => $"Este nodo pide un valor numérico para \"{n.TituloPregunta}\"{FormatearUnidad(n.Unidad)}.",
                NodoDateInputDefinicionDto n => $"Este nodo pide una fecha para \"{n.TituloPregunta}\".",
                NodoBooleanDefinicionDto n => $"Este nodo representa una decisión binaria sobre \"{n.TituloPregunta}\" con respuestas \"{n.EtiquetaVerdadero}\" y \"{n.EtiquetaFalso}\".",
                NodoTextInputDefinicionDto n => $"Este nodo pide texto libre para \"{n.TituloPregunta}\".",
                NodoDecisionDefinicionDto n => $"Este nodo evalúa {n.Reglas.Count} regla(s) lógicas y dirige el flujo según la primera condición que se cumpla.",
                NodoComputedDefinicionDto n => $"Este nodo calcula o asigna {n.Asignaciones.Count} variable(s) de contexto antes de continuar.",
                NodoInfoDefinicionDto n => $"Este nodo muestra información al usuario con {n.Bloques.Count} bloque(s) de contenido.",
                NodoResultDefinicionDto n => $"Este nodo presenta el resultado final o parcial con {n.Bloques.Count} bloque(s) de contenido.",
                NodoAlertDefinicionDto n => $"Este nodo muestra una alerta de severidad {n.Severidad} con {n.Bloques.Count} bloque(s) de contenido.",
                _ => $"Nodo de tipo {nodo.Tipo}."
            };
        }

        private static string ConstruirMensajeHallazgo(BusquedaResultadoDto hallazgo, string mensajeUsuario)
        {
            var recomendaciones = hallazgo.Recomendaciones
                .OrderByDescending(r => r.Prioridad)
                .ToList();

            if (recomendaciones.Count == 0)
            {
                return $"Encontré el hallazgo \"{hallazgo.HallazgoNombre}\", pero todavía no tiene recomendaciones enlazadas en la base actual.";
            }

            var principal = recomendaciones[0];
            var consulta = Normalizar(mensajeUsuario);
            var quiereManejo = ContieneAlguno(consulta, "tratamiento", "manejo", "conducta", "recomendacion", "recomendación", "guia", "guía", "diagnostico", "diagnóstico");

            if (quiereManejo)
            {
                var texto = ResumirTexto(principal.Texto, 260);
                return $"Para \"{hallazgo.HallazgoNombre}\", la recomendación principal disponible es: {texto}";
            }

            var titulos = recomendaciones
                .Take(2)
                .Select(r => r.Titulo)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

            if (titulos.Count > 0)
            {
                return $"Encontré el hallazgo \"{hallazgo.HallazgoNombre}\". Las recomendaciones más relevantes son: {string.Join("; ", titulos)}.";
            }

            return $"Encontré el hallazgo \"{hallazgo.HallazgoNombre}\" y hay recomendaciones asociadas disponibles para consultarlo.";
        }

        private static bool DebeBuscarHallazgo(string intent, string mensaje, bool esSolicitudListado)
        {
            if (esSolicitudListado)
                return false;

            if (intent == AssistantIntentTypes.Navigate && !ContieneAlguno(mensaje, "guia", "guía", "tratamiento", "diagnostico", "diagnóstico", "manejo", "recomendacion", "recomendación"))
                return false;

            return true;
        }

        private static bool DebeAgregarCitasAlgoritmo(
            string intent,
            bool esSolicitudListado,
            BusquedaResultadoDto? hallazgo,
            AssistantNodeContextDto? contextoNodo)
        {
            if (contextoNodo != null)
                return false;

            if (esSolicitudListado)
                return true;

            if (intent == AssistantIntentTypes.Navigate)
                return true;

            return hallazgo == null;
        }

        private static bool DebeOfrecerBuscarEnGuias(string mensaje, string intent, BusquedaResultadoDto? hallazgo)
        {
            if (hallazgo == null)
                return false;

            if (intent == AssistantIntentTypes.Navigate)
                return false;

            return ContieneAlguno(mensaje, "guia", "guía", "tratamiento", "diagnostico", "diagnóstico", "manejo", "recomendacion", "recomendación", "hallazgo");
        }

        private static bool DebeOfrecerCatalogo(string intent, string mensaje, List<AssistantAlgorithmCandidate> algoritmos)
        {
            if (algoritmos.Count == 0)
                return false;

            if (EsSolicitudDeListadoAlgoritmos(mensaje))
                return true;

            return intent == AssistantIntentTypes.Navigate && algoritmos.Count > 1;
        }

        private static bool EsConsultaPasoAPaso(string mensaje)
        {
            return ContieneAlguno(mensaje, "paso a paso", "flujo", "seguir", "ejecuta", "ejecutar", "algoritmo");
        }

        private static bool EsSolicitudDeListadoAlgoritmos(string mensaje)
        {
            return ContieneAlguno(
                mensaje,
                "lista de algoritmos",
                "algoritmos disponibles",
                "ver algoritmos",
                "muestrame los algoritmos",
                "muéstrame los algoritmos",
                "catalogo de algoritmos",
                "catálogo de algoritmos");
        }

        private static string FormatearOpciones(IEnumerable<string> opciones)
        {
            var lista = opciones.Where(o => !string.IsNullOrWhiteSpace(o)).Take(6).ToList();
            return lista.Count == 0 ? "sin opciones configuradas" : string.Join(", ", lista);
        }

        private static string FormatearUnidad(string? unidad)
        {
            return string.IsNullOrWhiteSpace(unidad) ? string.Empty : $" en {unidad}";
        }

        private static bool ContieneAlguno(string texto, params string[] terminos)
        {
            var normalizado = Normalizar(texto);
            return terminos.Any(t => normalizado.Contains(Normalizar(t), StringComparison.OrdinalIgnoreCase));
        }

        private static string Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            var textoNormalizado = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(textoNormalizado.Length);
            foreach (var c in textoNormalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), "\\s+", " ");
        }

        private static List<string> Tokenizar(string? texto)
        {
            return Normalizar(texto)
                .Split(new[] { ' ', ',', '.', ';', ':', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static int CalcularRelevanciaTexto(string? texto, IReadOnlyList<string> terminos)
        {
            if (string.IsNullOrWhiteSpace(texto) || terminos.Count == 0)
                return 0;

            var normalizado = Normalizar(texto);
            var score = 0;
            foreach (var termino in terminos)
            {
                if (normalizado.Equals(termino, StringComparison.OrdinalIgnoreCase))
                    score += 40;
                else if (normalizado.StartsWith(termino, StringComparison.OrdinalIgnoreCase))
                    score += 15;
                else if (normalizado.Contains(termino, StringComparison.OrdinalIgnoreCase))
                    score += 8;
            }

            return score;
        }

        private static int CalcularRelevanciaPorConceptos(
            IReadOnlyCollection<string> conceptosConsulta,
            IReadOnlyCollection<string> conceptosAlgoritmo)
        {
            if (conceptosConsulta.Count == 0 || conceptosAlgoritmo.Count == 0)
                return 0;

            var score = 0;
            foreach (var concepto in conceptosConsulta)
            {
                if (conceptosAlgoritmo.Any(c => string.Equals(c, concepto, StringComparison.OrdinalIgnoreCase)))
                {
                    score += 500;
                }
                else if (EsConceptoClinicoFuerte(concepto))
                {
                    score -= 350;
                }
            }

            return score;
        }

        private static HashSet<string> DetectarConceptosClinicos(string? texto)
        {
            var normalizado = Normalizar(texto);
            var conceptos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var definicion in ObtenerMapaConceptosClinicos())
            {
                if (definicion.Value.Any(alias => normalizado.Contains(alias, StringComparison.OrdinalIgnoreCase)))
                    conceptos.Add(definicion.Key);
            }

            return conceptos;
        }

        private static Dictionary<string, string[]> ObtenerMapaConceptosClinicos()
        {
            return new Dictionary<string, string[]>
            {
                ["cvv"] = new[]
                {
                    "cvv",
                    "vvc",
                    "candidiasis vulvovaginal",
                    "candidiasis vulvo vaginal",
                    "vulvovaginal",
                    "vulvo vaginal",
                    "vulvovaginitis candidiasica",
                    "vaginitis candidiasica",
                    "candida vaginal"
                },
                ["candidemia"] = new[]
                {
                    "candidemia",
                    "candida en sangre",
                    "fungemia por candida",
                    "infeccion candidemica",
                    "candidemia invasiva"
                }
            };
        }

        private static bool EsConceptoClinicoFuerte(string concepto)
        {
            return string.Equals(concepto, "cvv", StringComparison.OrdinalIgnoreCase)
                || string.Equals(concepto, "candidemia", StringComparison.OrdinalIgnoreCase);
        }

        private static string ResumirTexto(string? texto, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            var limpio = Regex.Replace(texto.Trim(), "\\s+", " ");
            if (limpio.Length <= maxLength)
                return limpio;

            return $"{limpio[..maxLength].TrimEnd()}...";
        }

        private static string Slugify(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            return Regex.Replace(texto.Trim().ToLowerInvariant(), "\\s+", "-");
        }

        private static AlgoritmoMetadataInterna? LeerMetadataAlgoritmo(string? json)
        {
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{", StringComparison.Ordinal))
                return null;

            try
            {
                return JsonSerializer.Deserialize<AlgoritmoMetadataInterna>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return null;
            }
        }

        private static VersionMetadataInterna? LeerMetadataVersion(string? json)
        {
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{", StringComparison.Ordinal))
                return null;

            try
            {
                return JsonSerializer.Deserialize<VersionMetadataInterna>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return null;
            }
        }

        private class AlgoritmoMetadataInterna
        {
            public string? Clave { get; set; }
            public string? Descripcion { get; set; }
            public string? CategoriaClave { get; set; }
            public string? EvidenciaRef { get; set; }
        }

        private class VersionMetadataInterna
        {
            public string? VersionClave { get; set; }
        }

        private class AssistantAlgorithmCandidate
        {
            public int Id { get; set; }
            public int VersionId { get; set; }
            public string Clave { get; set; } = string.Empty;
            public string Nombre { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public string CategoriaClave { get; set; } = string.Empty;
            public string CategoriaNombre { get; set; } = string.Empty;
            public string VersionClave { get; set; } = string.Empty;
            public string? EvidenciaRef { get; set; }
            public int Relevancia { get; set; }
            public List<string> Conceptos { get; set; } = new();
        }
    }
}
