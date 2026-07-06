using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GuiasClinicasAPI.DTOs.Assistant;
using Microsoft.Extensions.Configuration;

namespace GuiasClinicasAPI.Services
{
    public interface IAssistantLlmService
    {
        bool EstaHabilitado();
        bool EstaConfigurado();
        string ObtenerProveedor();
        string ObtenerModelo();
        Task<AssistantLlmResultDto?> GenerarRespuestaAsync(AssistantLlmInputDto input, CancellationToken cancellationToken = default);
    }

    public class GeminiLlmService : IAssistantLlmService
    {
        private readonly string? _apiKey;
        private readonly string _model;
        private readonly string _baseUrl;
        private readonly bool _habilitado;
        private static readonly Regex EmailRegex = new(
            @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex LongNumberRegex = new(
            @"\b\d{6,}\b",
            RegexOptions.Compiled);
        private static readonly Regex DateRegex = new(
            @"\b\d{1,2}[/-]\d{1,2}[/-]\d{2,4}\b",
            RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new(
            @"(?:\+?\d[\d\s\-\(\)]{7,}\d)",
            RegexOptions.Compiled);

        public GeminiLlmService(IConfiguration configuration)
        {
            _apiKey = configuration["Gemini:ApiKey"];
            if (string.IsNullOrWhiteSpace(_apiKey))
                _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            _model = configuration["Gemini:Model"] ?? "gemini-2.5-flash-lite";
            _baseUrl = configuration["Gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1beta";
            _habilitado = bool.TryParse(configuration["Gemini:Habilitado"], out var habilitado)
                ? habilitado
                : true;
        }

        public bool EstaHabilitado() => _habilitado;

        public bool EstaConfigurado() => _habilitado && !string.IsNullOrWhiteSpace(_apiKey);

        public string ObtenerProveedor() => "gemini";

        public string ObtenerModelo() => _model;

        public async Task<AssistantLlmResultDto?> GenerarRespuestaAsync(AssistantLlmInputDto input, CancellationToken cancellationToken = default)
        {
            if (!EstaConfigurado())
                return null;

            using var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(45)
            };

            client.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new
                            {
                                text = ConstruirPrompt(input)
                            }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.2,
                    responseMimeType = "application/json",
                    responseJsonSchema = ConstruirSchemaRespuesta()
                }
            };

            var requestJson = JsonSerializer.Serialize(payload);
            using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync($"{_baseUrl}/models/{_model}:generateContent", content, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Gemini devolvió un error {(int)response.StatusCode}.");

            var jsonRespuesta = ExtraerJsonRespuesta(responseBody);
            if (string.IsNullOrWhiteSpace(jsonRespuesta))
                return null;

            var resultado = JsonSerializer.Deserialize<AssistantLlmRawResultDto>(LimpiarJson(jsonRespuesta), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (resultado == null || string.IsNullOrWhiteSpace(resultado.Message))
                return null;

            return new AssistantLlmResultDto
            {
                Message = resultado.Message.Trim(),
                Intent = string.IsNullOrWhiteSpace(resultado.Intent)
                    ? input.IntentSugerido
                    : resultado.Intent.Trim().ToLowerInvariant(),
                Advertencias = resultado.Warnings ?? new List<string>(),
                PrimaryActionType = resultado.PrimaryActionType,
                Provider = ObtenerProveedor(),
                Model = ObtenerModelo()
            };
        }

        private static string ConstruirPrompt(AssistantLlmInputDto input)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Eres un asistente clinico educativo integrado a una app de guias clinicas.");
            sb.AppendLine("Debes responder SOLO con la informacion proporcionada por el backend.");
            sb.AppendLine("No inventes datos, no cites fuentes inexistentes y no des recomendaciones fuera del contexto.");
            sb.AppendLine("Si el contexto es insuficiente, dilo explicitamente.");
            sb.AppendLine("No hables de ti mismo ni del modelo.");
            sb.AppendLine("Nunca confundas enfermedades o sindromes clinicos parecidos. Por ejemplo: candidemia no es lo mismo que candidiasis vulvovaginal.");
            sb.AppendLine("Si existen citas de tipo hallazgo o recomendacion, prioriza resumir ese contenido antes de empujar al usuario a un algoritmo.");
            sb.AppendLine("Solo favorece abrir un algoritmo cuando la consulta sea realmente de navegacion, flujo, paso a paso o el backend ya haya dejado esa accion como la mejor opcion.");
            sb.AppendLine("No asumas que siempre debes usar una accion. Si no hace falta, primaryActionType debe ser null.");
            sb.AppendLine();
            sb.AppendLine($"Consulta del usuario: {SanitizarTextoParaPrompt(input.MensajeUsuario, 500)}");
            sb.AppendLine($"Intent sugerido por backend: {input.IntentSugerido}");
            sb.AppendLine($"Hay contexto suficiente: {(input.TieneContexto ? "si" : "no")}");
            sb.AppendLine();

            if (input.NodeContext != null)
            {
                sb.AppendLine("Contexto de nodo actual:");
                sb.AppendLine($"- Algoritmo: {SanitizarTextoParaPrompt(input.NodeContext.AlgoritmoNombre, 160)}");
                sb.AppendLine($"- Nodo: {SanitizarTextoParaPrompt(input.NodeContext.TituloVisible, 160)}");
                sb.AppendLine($"- Tipo: {SanitizarTextoParaPrompt(input.NodeContext.NodoTipo, 60)}");
                sb.AppendLine($"- Resumen: {SanitizarTextoParaPrompt(input.NodeContext.Resumen, 280)}");
                sb.AppendLine();
            }

            sb.AppendLine("Citas disponibles:");
            if (input.Citations.Count == 0)
            {
                sb.AppendLine("- Sin citas estructuradas disponibles.");
            }
            else
            {
                foreach (var cita in input.Citations.Take(8))
                {
                    sb.AppendLine(
                        $"- [{cita.TipoFuente}] {SanitizarTextoParaPrompt(cita.Titulo, 180)}: {SanitizarTextoParaPrompt(cita.Descripcion, 260)}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("Acciones disponibles:");
            foreach (var accion in input.Actions.Take(8))
            {
                sb.AppendLine($"- {accion.Type}: {SanitizarTextoParaPrompt(accion.Label, 120)}");
            }

            sb.AppendLine();
            sb.AppendLine("Responde en JSON valido siguiendo el esquema solicitado.");
            sb.AppendLine("El campo message debe ser claro, clinico, breve y util.");
            sb.AppendLine("Solo usa un intent entre: search, navigate, explain.");
            sb.AppendLine("Si eliges primaryActionType, debe ser una de las acciones disponibles o null.");
            sb.AppendLine("Si la consulta pide lista de algoritmos, enumera los algoritmos disponibles y no redirijas a uno especifico salvo que el usuario lo pida.");
            return sb.ToString();
        }

        private static string SanitizarTextoParaPrompt(string? texto, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            var limpio = texto.Trim();
            limpio = EmailRegex.Replace(limpio, "[EMAIL]");
            limpio = PhoneRegex.Replace(limpio, "[TELEFONO]");
            limpio = DateRegex.Replace(limpio, "[FECHA]");
            limpio = LongNumberRegex.Replace(limpio, "[ID]");
            limpio = Regex.Replace(limpio, "\\s+", " ");

            if (limpio.Length <= maxLength)
                return limpio;

            return $"{limpio[..maxLength].TrimEnd()}...";
        }

        private static object ConstruirSchemaRespuesta()
        {
            return new
            {
                type = "object",
                properties = new
                {
                    message = new { type = "string" },
                    intent = new
                    {
                        type = "string",
                        @enum = new[] { "search", "navigate", "explain" }
                    },
                    warnings = new
                    {
                        type = "array",
                        items = new { type = "string" }
                    },
                    primaryActionType = new
                    {
                        type = new[] { "string", "null" }
                    }
                },
                required = new[] { "message", "intent", "warnings", "primaryActionType" }
            };
        }

        private static string? ExtraerJsonRespuesta(string responseBody)
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                return null;

            var first = candidates[0];
            if (!first.TryGetProperty("content", out var content))
                return null;

            if (!content.TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0)
                return null;

            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var textElement))
                    return textElement.GetString();
            }

            return null;
        }

        private static string LimpiarJson(string json)
        {
            var limpio = json.Trim();
            if (limpio.StartsWith("```", StringComparison.Ordinal))
            {
                limpio = limpio.Trim('`').Trim();
                if (limpio.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                    limpio = limpio[4..].Trim();
            }

            return limpio;
        }

        private class AssistantLlmRawResultDto
        {
            public string? Message { get; set; }
            public string? Intent { get; set; }
            public List<string>? Warnings { get; set; }
            public string? PrimaryActionType { get; set; }
        }
    }

    public class AssistantLlmInputDto
    {
        public string MensajeUsuario { get; set; } = string.Empty;
        public string IntentSugerido { get; set; } = AssistantIntentTypes.Search;
        public bool TieneContexto { get; set; }
        public AssistantNodeContextDto? NodeContext { get; set; }
        public List<AssistantCitationDto> Citations { get; set; } = new();
        public List<AssistantActionDto> Actions { get; set; } = new();
    }

    public class AssistantLlmResultDto
    {
        public string Message { get; set; } = string.Empty;
        public string Intent { get; set; } = AssistantIntentTypes.Search;
        public List<string> Advertencias { get; set; } = new();
        public string? PrimaryActionType { get; set; }
        public string Provider { get; set; } = "gemini";
        public string Model { get; set; } = string.Empty;
    }
}
