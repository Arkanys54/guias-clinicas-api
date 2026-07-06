using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GuiasClinicasAPI.Services
{
    public interface IPushNotificationService
    {
        Task NotificarNuevaAlertaClinicaAsync(AlertasClinicas alerta);
    }

    public class PushNotificationService : IPushNotificationService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly PushNotificationsOptions _options;
        private readonly ILogger<PushNotificationService> _logger;

        public PushNotificationService(
            AppDbContext context,
            HttpClient httpClient,
            IOptions<PushNotificationsOptions> options,
            ILogger<PushNotificationService> logger)
        {
            _context = context;
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task NotificarNuevaAlertaClinicaAsync(AlertasClinicas alerta)
        {
            if (alerta == null || !_options.Habilitado)
                return;

            var proveedor = Normalizar(_options.ProveedorPredeterminado, "expo");
            if (proveedor != "expo")
            {
                _logger.LogWarning("Proveedor push no soportado: {Proveedor}", proveedor);
                return;
            }

            var dispositivos = await _context.DispositivosPush
                .Where(d =>
                    d.UsuarioId == alerta.MedicoId
                    && d.Activo
                    && d.PermisosOtorgados
                    && d.Proveedor == proveedor)
                .OrderBy(d => d.Id)
                .ToListAsync();

            if (!dispositivos.Any())
                return;

            var dispositivosDestino = SeleccionarDispositivosDestino(dispositivos);
            if (!dispositivosDestino.Any())
            {
                await _context.SaveChangesAsync();
                return;
            }

            var mensajes = dispositivosDestino
                .Select(dispositivo => CrearMensajeExpo(alerta, dispositivo))
                .ToList();

            using var request = new HttpRequestMessage(HttpMethod.Post, _options.ExpoEndpoint)
            {
                Content = JsonContent.Create(mensajes)
            };

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrWhiteSpace(_options.ExpoAccessToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ExpoAccessToken);

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request);
            }
            catch (Exception ex)
            {
                RegistrarErrorGeneral(dispositivosDestino, $"No se pudo conectar con Expo: {ex.Message}");
                await _context.SaveChangesAsync();
                _logger.LogError(ex, "Error enviando push de alerta clínica {AlertaId}", alerta.Id);
                return;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                RegistrarErrorGeneral(
                    dispositivosDestino,
                    $"Expo respondió {(int)response.StatusCode}: {Truncar(responseContent, 350)}");
                await _context.SaveChangesAsync();
                _logger.LogWarning(
                    "Expo rechazó el envío de la alerta {AlertaId} con código {StatusCode}",
                    alerta.Id,
                    response.StatusCode);
                return;
            }

            ExpoPushResponse? parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<ExpoPushResponse>(responseContent);
            }
            catch (JsonException ex)
            {
                RegistrarErrorGeneral(dispositivosDestino, "No se pudo interpretar la respuesta de Expo.");
                await _context.SaveChangesAsync();
                _logger.LogError(ex, "Respuesta inválida de Expo al enviar la alerta {AlertaId}", alerta.Id);
                return;
            }

            for (var index = 0; index < dispositivosDestino.Count; index++)
            {
                var ticket = parsed?.Data.ElementAtOrDefault(index);
                AplicarResultado(dispositivosDestino[index], ticket);
            }

            await _context.SaveChangesAsync();
        }

        private ExpoPushMessage CrearMensajeExpo(AlertasClinicas alerta, DispositivosPush dispositivo)
        {
            var data = new Dictionary<string, string?>
            {
                ["tipo"] = "alerta_clinica",
                ["alertaId"] = alerta.Id.ToString(),
                ["eventoClinicoId"] = alerta.EventoClinicoId.ToString(),
                ["pacienteId"] = alerta.PacienteId.ToString(),
                ["medicoId"] = alerta.MedicoId.ToString(),
                ["nivel"] = alerta.Nivel,
                ["tipoAlerta"] = alerta.TipoAlerta,
                ["algoritmoSugeridoId"] = alerta.AlgoritmoSugeridoId?.ToString(),
                ["screen"] = "alertas",
                ["route"] = $"/alertas/{alerta.Id}",
                ["deepLink"] = $"guiasclinicas://alertas/{alerta.Id}"
            };

            return new ExpoPushMessage
            {
                To = dispositivo.Token,
                Title = alerta.Titulo,
                Body = alerta.Mensaje,
                Sound = "default",
                Priority = _options.Prioridad,
                ChannelId = dispositivo.Plataforma == "android" ? _options.AndroidChannelId : null,
                Ttl = _options.TtlSegundos,
                Data = data
            };
        }

        private static void AplicarResultado(DispositivosPush dispositivo, ExpoPushTicket? ticket)
        {
            if (ticket?.Status?.Equals("ok", StringComparison.OrdinalIgnoreCase) == true)
            {
                // "ok" solo confirma que Expo aceptó el mensaje, no que FCM lo entregó.
                // Guardamos el ticketId para que PushReceiptCheckerService verifique
                // la entrega real consultando el endpoint de receipts de Expo.
                dispositivo.UltimoTicketId = ticket.Id;
                dispositivo.UltimoError = null;
                return;
            }

            dispositivo.UltimoTicketId = null;

            var detalle = ticket?.Details?.Error;
            var mensaje = ticket?.Message ?? "Expo no devolvió ticket para este dispositivo.";
            dispositivo.UltimoError = string.IsNullOrWhiteSpace(detalle)
                ? Truncar(mensaje, 500)
                : Truncar($"{detalle}: {mensaje}", 500);

            if (detalle?.Equals("DeviceNotRegistered", StringComparison.OrdinalIgnoreCase) == true)
                dispositivo.Activo = false;
        }

        private static void RegistrarErrorGeneral(IEnumerable<DispositivosPush> dispositivos, string mensaje)
        {
            var error = Truncar(mensaje, 500);
            foreach (var dispositivo in dispositivos)
                dispositivo.UltimoError = error;
        }

        private static List<DispositivosPush> SeleccionarDispositivosDestino(
            IReadOnlyCollection<DispositivosPush> dispositivos)
        {
            var ahora = DateTime.UtcNow;
            var seleccionados = new List<DispositivosPush>();

            foreach (var grupo in dispositivos.GroupBy(d => d.Plataforma, StringComparer.OrdinalIgnoreCase))
            {
                var ordenados = grupo
                    .OrderByDescending(d => d.UltimoRegistro)
                    .ThenByDescending(d => d.Id)
                    .ToList();

                var produccion = ordenados
                    .Where(d => EsAmbienteProduccion(d.Ambiente))
                    .ToList();

                if (produccion.Any())
                {
                    seleccionados.AddRange(produccion);

                    foreach (var tokenDesarrollo in ordenados.Where(d => EsAmbienteDesarrollo(d.Ambiente)))
                    {
                        tokenDesarrollo.Activo = false;
                        tokenDesarrollo.UltimoRegistro = ahora;
                        tokenDesarrollo.UltimoError =
                            "Token de desarrollo desactivado automáticamente porque existe una build productiva activa.";
                    }

                    continue;
                }

                var desarrollo = ordenados
                    .Where(d => EsAmbienteDesarrollo(d.Ambiente))
                    .ToList();

                if (desarrollo.Any())
                {
                    seleccionados.Add(desarrollo[0]);

                    foreach (var tokenObsoleto in desarrollo.Skip(1))
                    {
                        tokenObsoleto.Activo = false;
                        tokenObsoleto.UltimoRegistro = ahora;
                        tokenObsoleto.UltimoError =
                            "Token de desarrollo desactivado automáticamente por ser un registro obsoleto.";
                    }

                    continue;
                }

                if (ordenados.Any())
                    seleccionados.Add(ordenados[0]);
            }

            return seleccionados
                .OrderBy(d => d.Id)
                .ToList();
        }

        private static bool EsAmbienteProduccion(string? ambiente)
        {
            return string.Equals(ambiente, "production", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EsAmbienteDesarrollo(string? ambiente)
        {
            return string.Equals(ambiente, "development", StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalizar(string? valor, string valorPredeterminado)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? valorPredeterminado
                : valor.Trim().ToLowerInvariant();
        }

        private static string Truncar(string? valor, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            return valor.Length <= maxLength
                ? valor
                : valor[..maxLength];
        }

        private sealed class ExpoPushMessage
        {
            [JsonPropertyName("to")]
            public string To { get; set; }

            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("body")]
            public string Body { get; set; }

            [JsonPropertyName("sound")]
            public string? Sound { get; set; }

            [JsonPropertyName("priority")]
            public string Priority { get; set; }

            [JsonPropertyName("channelId")]
            public string? ChannelId { get; set; }

            [JsonPropertyName("ttl")]
            public int Ttl { get; set; }

            [JsonPropertyName("data")]
            public Dictionary<string, string?> Data { get; set; } = new();
        }

        private sealed class ExpoPushResponse
        {
            [JsonPropertyName("data")]
            public List<ExpoPushTicket> Data { get; set; } = new();
        }

        private sealed class ExpoPushTicket
        {
            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("id")]
            public string? Id { get; set; }

            [JsonPropertyName("message")]
            public string? Message { get; set; }

            [JsonPropertyName("details")]
            public ExpoPushTicketDetails? Details { get; set; }
        }

        private sealed class ExpoPushTicketDetails
        {
            [JsonPropertyName("error")]
            public string? Error { get; set; }
        }
    }
}
