using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.PushNotifications;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.Options;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DispositivosPushController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IDispositivosPushService _dispositivosPushService;
        private readonly IConfiguration _configuration;

        public DispositivosPushController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _dispositivosPushService = new DispositivosPushService(context);
        }

        [HttpGet("mis-dispositivos")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<DispositivoPushDto>>> GetMisDispositivos()
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var dispositivos = await _dispositivosPushService.ObtenerMisDispositivosAsync(usuarioActual.Id);
            return Ok(dispositivos);
        }

        [HttpPost("registrar")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<DispositivoPushDto>> Registrar(
            [FromBody] RegistrarDispositivoPushRequestDto request)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            try
            {
                var dispositivo = await _dispositivosPushService.RegistrarAsync(request, usuarioActual);
                return Ok(dispositivo);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("desactivar-token")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> DesactivarToken(
            [FromBody] DesactivarDispositivoPushRequestDto request)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            try
            {
                var actualizado = await _dispositivosPushService.DesactivarPorTokenAsync(
                    usuarioActual.Id,
                    request?.Token ?? string.Empty,
                    request?.Motivo);

                if (!actualizado)
                    return NotFound(new { mensaje = "No se encontró un dispositivo registrado con ese token." });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id:int}/estado")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<DispositivoPushDto>> ActualizarEstado(
            int id,
            [FromBody] ActualizarEstadoDispositivoPushRequestDto request)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            try
            {
                var dispositivo = await _dispositivosPushService.ActualizarEstadoAsync(id, usuarioActual.Id, request);
                if (dispositivo == null)
                    return NotFound(new { mensaje = "No se encontró el dispositivo solicitado." });

                return Ok(dispositivo);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        /// <summary>
        /// Envía un push de prueba al dispositivo activo del usuario actual y devuelve
        /// la respuesta cruda de Expo (ticket) + el receipt consultado ~5 s después.
        /// Úsalo para diagnosticar por qué no llegan las notificaciones.
        /// </summary>
        [HttpPost("test-push")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> TestPush()
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var dispositivos = await _context.DispositivosPush
                .Where(d => d.UsuarioId == usuarioActual.Id)
                .OrderByDescending(d => d.UltimoRegistro)
                .ToListAsync();

            if (!dispositivos.Any())
                return BadRequest(new { mensaje = "No hay dispositivos registrados para este usuario." });

            var opts = _configuration.GetSection("PushNotifications").Get<PushNotificationsOptions>()
                       ?? new PushNotificationsOptions();

            var mensajes = dispositivos.Select(d => new
            {
                to = d.Token,
                title = "🔔 Push de diagnóstico",
                body = $"Prueba enviada a las {DateTime.Now:HH:mm:ss} · dispositivo {d.Id}",
                sound = "default",
                channelId = d.Plataforma == "android" ? opts.AndroidChannelId : (string?)null,
                data = new { tipo = "diagnostico", ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds() }
            }).ToList();

            // ── 1. Enviar pushes a Expo ──────────────────────────────────────
            string ticketRaw;
            int httpStatus;
            object? ticketParsed;

            using var client = new HttpClient();
            using var sendRequest = new HttpRequestMessage(HttpMethod.Post, opts.ExpoEndpoint)
            {
                Content = JsonContent.Create(mensajes)
            };
            sendRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrWhiteSpace(opts.ExpoAccessToken))
                sendRequest.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", opts.ExpoAccessToken);

            try
            {
                var sendResponse = await client.SendAsync(sendRequest);
                httpStatus = (int)sendResponse.StatusCode;
                ticketRaw = await sendResponse.Content.ReadAsStringAsync();
                ticketParsed = JsonSerializer.Deserialize<object>(ticketRaw);
            }
            catch (Exception ex)
            {
                return StatusCode(502, new
                {
                    error = "No se pudo conectar con Expo",
                    detalle = ex.Message,
                    dispositivos = dispositivos.Select(MapearResumen)
                });
            }

            // ── 2. Extraer ticketIds del response ────────────────────────────
            var ticketIds = new List<string>();
            try
            {
                using var doc = JsonDocument.Parse(ticketRaw);
                if (doc.RootElement.TryGetProperty("data", out var dataArr))
                {
                    foreach (var el in dataArr.EnumerateArray())
                    {
                        if (el.TryGetProperty("id", out var idEl) && idEl.ValueKind == JsonValueKind.String)
                        {
                            var tid = idEl.GetString();
                            if (!string.IsNullOrWhiteSpace(tid)) ticketIds.Add(tid!);
                        }
                    }
                }
            }
            catch { /* se deja ticketIds vacío */ }

            // ── 3. Esperar y consultar receipts ──────────────────────────────
            string? receiptRaw = null;
            object? receiptParsed = null;

            if (ticketIds.Any())
            {
                await Task.Delay(TimeSpan.FromSeconds(5));

                using var receiptRequest = new HttpRequestMessage(HttpMethod.Post, opts.ExpoReceiptsEndpoint)
                {
                    Content = JsonContent.Create(new { ids = ticketIds })
                };
                receiptRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                if (!string.IsNullOrWhiteSpace(opts.ExpoAccessToken))
                    receiptRequest.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", opts.ExpoAccessToken);

                try
                {
                    var receiptResponse = await client.SendAsync(receiptRequest);
                    receiptRaw = await receiptResponse.Content.ReadAsStringAsync();
                    receiptParsed = JsonSerializer.Deserialize<object>(receiptRaw);
                }
                catch (Exception ex)
                {
                    receiptRaw = $"Error al consultar receipts: {ex.Message}";
                }
            }

            return Ok(new
            {
                usuarioId = usuarioActual.Id,
                dispositivos = dispositivos.Select(MapearResumen),
                expoSendHttpStatus = httpStatus,
                expoTicketResponse = ticketParsed ?? ticketRaw,
                ticketIdsExtraidos = ticketIds,
                expoReceiptResponse = receiptParsed ?? receiptRaw ?? "No se pudo obtener (sin ticketIds)",
                instrucciones = new[]
                {
                    "expoTicketResponse: el ticket con status=ok solo confirma que Expo ACEPTÓ el mensaje.",
                    "expoReceiptResponse: el receipt confirma si FCM/APNs ENTREGÓ el mensaje al dispositivo.",
                    "Si el receipt tiene status=error, el campo details.error indica la causa exacta.",
                    "Error InvalidCredentials → las credenciales FCM no están configuradas en expo.dev.",
                    "Error DeviceNotRegistered → el token expiró; el usuario debe re-registrarse.",
                    "Si ticketIdsExtraidos está vacío, Expo rechazó todos los tokens (revisar expoTicketResponse)."
                }
            });
        }

        private static object MapearResumen(DispositivosPush d) => new
        {
            d.Id,
            d.Token,
            d.Plataforma,
            d.Ambiente,
            d.Activo,
            d.PermisosOtorgados,
            d.UltimoError,
            d.UltimoEnvioExitoso,
            d.UltimoTicketId
        };

        private async Task<Usuarios?> ObtenerUsuarioActualAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);
        }
    }
}
