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
    public class PushReceiptCheckerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<PushReceiptCheckerService> _logger;
        private readonly TimeSpan _interval;
        private readonly string _receiptsEndpoint;
        private readonly string? _accessToken;
        private readonly bool _habilitado;

        public PushReceiptCheckerService(
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            IOptions<PushNotificationsOptions> options,
            ILogger<PushReceiptCheckerService> logger)
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _habilitado = options.Value.Habilitado;
            _interval = TimeSpan.FromSeconds(options.Value.IntervalReceiptsSegundos);
            _receiptsEndpoint = options.Value.ExpoReceiptsEndpoint;
            _accessToken = options.Value.ExpoAccessToken;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_habilitado)
                return;

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(_interval, stoppingToken).ConfigureAwait(false);

                try
                {
                    await VerificarReceiptsAsync(stoppingToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al verificar push receipts de Expo");
                }
            }
        }

        private async Task VerificarReceiptsAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var dispositivos = await context.DispositivosPush
                .Where(d => d.UltimoTicketId != null)
                .ToListAsync(ct);

            if (!dispositivos.Any())
                return;

            _logger.LogInformation(
                "Verificando receipts de Expo para {Count} dispositivo(s) con ticket pendiente",
                dispositivos.Count);

            foreach (var lote in dispositivos.Chunk(300))
            {
                var ids = lote.Select(d => d.UltimoTicketId!).ToList();
                var receipts = await ObtenerReceiptsAsync(ids, ct);

                foreach (var dispositivo in lote)
                {
                    if (receipts.TryGetValue(dispositivo.UltimoTicketId!, out var receipt))
                        AplicarReceipt(dispositivo, receipt);
                }
            }

            await context.SaveChangesAsync(ct);
        }

        private async Task<Dictionary<string, ExpoReceipt>> ObtenerReceiptsAsync(
            IEnumerable<string> ids, CancellationToken ct)
        {
            var client = _httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, _receiptsEndpoint)
            {
                Content = JsonContent.Create(new { ids })
            };
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrWhiteSpace(_accessToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            HttpResponseMessage response;
            try
            {
                response = await client.SendAsync(request, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo conectar con el endpoint de receipts de Expo: {Endpoint}", _receiptsEndpoint);
                return new Dictionary<string, ExpoReceipt>();
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Expo receipts respondió {StatusCode} al consultar {Count} ticket(s)",
                    (int)response.StatusCode,
                    ids.Count());
                return new Dictionary<string, ExpoReceipt>();
            }

            var content = await response.Content.ReadAsStringAsync(ct);
            try
            {
                var parsed = JsonSerializer.Deserialize<ExpoReceiptResponse>(content);
                return parsed?.Data ?? new Dictionary<string, ExpoReceipt>();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "No se pudo interpretar la respuesta de receipts de Expo");
                return new Dictionary<string, ExpoReceipt>();
            }
        }

        private void AplicarReceipt(DispositivosPush dispositivo, ExpoReceipt receipt)
        {
            var ticketId = dispositivo.UltimoTicketId;
            dispositivo.UltimoTicketId = null;

            if (receipt.Status?.Equals("ok", StringComparison.OrdinalIgnoreCase) == true)
            {
                dispositivo.UltimoEnvioExitoso = DateTime.UtcNow;
                dispositivo.UltimoError = null;
                _logger.LogInformation(
                    "Push entregado correctamente al dispositivo {DispositivoId} (ticket {TicketId})",
                    dispositivo.Id, ticketId);
                return;
            }

            var error = receipt.Details?.Error;
            var mensaje = receipt.Message ?? "Expo receipt reportó error sin detalle.";
            dispositivo.UltimoError = string.IsNullOrWhiteSpace(error)
                ? Truncar(mensaje, 500)
                : Truncar($"{error}: {mensaje}", 500);

            if (error?.Equals("DeviceNotRegistered", StringComparison.OrdinalIgnoreCase) == true)
                dispositivo.Activo = false;

            _logger.LogWarning(
                "Push NO entregado al dispositivo {DispositivoId} (ticket {TicketId}): {Error}",
                dispositivo.Id, ticketId, dispositivo.UltimoError);
        }

        private static string Truncar(string? valor, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;
            return valor.Length <= maxLength ? valor : valor[..maxLength];
        }

        private sealed class ExpoReceiptResponse
        {
            [JsonPropertyName("data")]
            public Dictionary<string, ExpoReceipt> Data { get; set; } = new();
        }

        private sealed class ExpoReceipt
        {
            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("message")]
            public string? Message { get; set; }

            [JsonPropertyName("details")]
            public ExpoReceiptDetails? Details { get; set; }
        }

        private sealed class ExpoReceiptDetails
        {
            [JsonPropertyName("error")]
            public string? Error { get; set; }
        }
    }
}
