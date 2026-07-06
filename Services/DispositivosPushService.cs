using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.PushNotifications;
using GuiasClinicasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Services
{
    public interface IDispositivosPushService
    {
        Task<IReadOnlyList<DispositivoPushDto>> ObtenerMisDispositivosAsync(int usuarioId);
        Task<DispositivoPushDto> RegistrarAsync(RegistrarDispositivoPushRequestDto request, Usuarios usuarioActual);
        Task<DispositivoPushDto?> ActualizarEstadoAsync(
            int dispositivoId,
            int usuarioId,
            ActualizarEstadoDispositivoPushRequestDto request);
        Task<bool> DesactivarPorTokenAsync(int usuarioId, string token, string? motivo);
    }

    public class DispositivosPushService : IDispositivosPushService
    {
        private readonly AppDbContext _context;

        public DispositivosPushService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<DispositivoPushDto>> ObtenerMisDispositivosAsync(int usuarioId)
        {
            var dispositivos = await _context.DispositivosPush
                .AsNoTracking()
                .Where(d => d.UsuarioId == usuarioId)
                .OrderByDescending(d => d.UltimoRegistro)
                .ThenByDescending(d => d.Id)
                .ToListAsync();

            return dispositivos.Select(Mapear).ToList();
        }

        public async Task<DispositivoPushDto> RegistrarAsync(RegistrarDispositivoPushRequestDto request, Usuarios usuarioActual)
        {
            if (request == null)
                throw new InvalidOperationException("Debes enviar la información del dispositivo.");

            var token = request.Token?.Trim();
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("El token push es obligatorio.");

            var ahora = DateTime.UtcNow;
            var plataforma = Normalizar(request.Plataforma, "android");
            var proveedor = Normalizar(request.Proveedor, "expo");
            var ambiente = Normalizar(request.Ambiente, "production");

            var dispositivo = await _context.DispositivosPush
                .FirstOrDefaultAsync(d => d.Token == token);

            if (dispositivo == null)
            {
                dispositivo = new DispositivosPush
                {
                    Token = token,
                    FechaRegistro = ahora
                };
                _context.DispositivosPush.Add(dispositivo);
            }

            dispositivo.UsuarioId = usuarioActual.Id;
            dispositivo.Plataforma = plataforma;
            dispositivo.Proveedor = proveedor;
            dispositivo.DispositivoId = Limpiar(request.DispositivoId);
            dispositivo.NombreDispositivo = Limpiar(request.NombreDispositivo);
            dispositivo.Modelo = Limpiar(request.Modelo);
            dispositivo.SistemaOperativo = Limpiar(request.SistemaOperativo);
            dispositivo.AppVersion = Limpiar(request.AppVersion);
            dispositivo.Ambiente = ambiente;
            dispositivo.PermisosOtorgados = request.PermisosOtorgados;
            dispositivo.Activo = request.PermisosOtorgados;
            dispositivo.UltimoRegistro = ahora;
            dispositivo.UltimoError = null;

            if (request.PermisosOtorgados)
            {
                var otrosTokensActivos = await _context.DispositivosPush
                    .Where(d =>
                        d.UsuarioId == usuarioActual.Id
                        && d.Id != dispositivo.Id
                        && d.Activo
                        && d.Plataforma == plataforma
                        && d.Proveedor == proveedor)
                    .ToListAsync();

                var tokensProduccionActivos = otrosTokensActivos
                    .Where(d => EsAmbienteProduccion(d.Ambiente))
                    .ToList();

                if (EsAmbienteProduccion(ambiente))
                {
                    var tokensDesarrolloActivos = otrosTokensActivos
                        .Where(d => EsAmbienteDesarrollo(d.Ambiente))
                        .ToList();

                    DesactivarTokens(
                        tokensDesarrolloActivos,
                        ahora,
                        "Token de desarrollo desactivado automáticamente porque existe una build productiva activa.");
                }
                else if (EsAmbienteDesarrollo(ambiente))
                {
                    if (tokensProduccionActivos.Any())
                    {
                        dispositivo.Activo = false;
                        dispositivo.UltimoError =
                            "Token de desarrollo desactivado automáticamente porque existe una build productiva activa.";
                    }
                    else
                    {
                        var otrosTokensDesarrolloActivos = otrosTokensActivos
                            .Where(d => EsAmbienteDesarrollo(d.Ambiente))
                            .ToList();

                        DesactivarTokens(
                            otrosTokensDesarrolloActivos,
                            ahora,
                            "Token de desarrollo reemplazado por un registro más reciente.");
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Mapear(dispositivo);
        }

        public async Task<DispositivoPushDto?> ActualizarEstadoAsync(
            int dispositivoId,
            int usuarioId,
            ActualizarEstadoDispositivoPushRequestDto request)
        {
            if (request == null)
                throw new InvalidOperationException("Debes enviar el estado del dispositivo.");

            var dispositivo = await _context.DispositivosPush
                .FirstOrDefaultAsync(d => d.Id == dispositivoId && d.UsuarioId == usuarioId);

            if (dispositivo == null)
                return null;

            dispositivo.PermisosOtorgados = request.PermisosOtorgados ?? dispositivo.PermisosOtorgados;
            dispositivo.Activo = dispositivo.PermisosOtorgados && request.Activo;
            dispositivo.UltimoRegistro = DateTime.UtcNow;

            if (dispositivo.Activo)
                dispositivo.UltimoError = null;

            await _context.SaveChangesAsync();
            return Mapear(dispositivo);
        }

        public async Task<bool> DesactivarPorTokenAsync(int usuarioId, string token, string? motivo)
        {
            var tokenLimpio = token?.Trim();
            if (string.IsNullOrWhiteSpace(tokenLimpio))
                throw new InvalidOperationException("El token push es obligatorio.");

            var dispositivo = await _context.DispositivosPush
                .FirstOrDefaultAsync(d => d.UsuarioId == usuarioId && d.Token == tokenLimpio);

            if (dispositivo == null)
                return false;

            dispositivo.Activo = false;
            dispositivo.UltimoRegistro = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(motivo))
                dispositivo.UltimoError = motivo.Trim();

            await _context.SaveChangesAsync();
            return true;
        }

        private static DispositivoPushDto Mapear(DispositivosPush dispositivo)
        {
            return new DispositivoPushDto
            {
                Id = dispositivo.Id,
                Token = dispositivo.Token,
                Plataforma = dispositivo.Plataforma,
                Proveedor = dispositivo.Proveedor,
                DispositivoId = dispositivo.DispositivoId,
                NombreDispositivo = dispositivo.NombreDispositivo,
                Modelo = dispositivo.Modelo,
                SistemaOperativo = dispositivo.SistemaOperativo,
                AppVersion = dispositivo.AppVersion,
                Ambiente = dispositivo.Ambiente,
                PermisosOtorgados = dispositivo.PermisosOtorgados,
                Activo = dispositivo.Activo,
                FechaRegistro = dispositivo.FechaRegistro,
                UltimoRegistro = dispositivo.UltimoRegistro,
                UltimoEnvioExitoso = dispositivo.UltimoEnvioExitoso,
                UltimoError = dispositivo.UltimoError
            };
        }

        private static string Normalizar(string? valor, string valorPredeterminado)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? valorPredeterminado
                : valor.Trim().ToLowerInvariant();
        }

        private static string? Limpiar(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }

        private static void DesactivarTokens(
            IEnumerable<DispositivosPush> dispositivos,
            DateTime fecha,
            string motivo)
        {
            foreach (var dispositivo in dispositivos)
            {
                dispositivo.Activo = false;
                dispositivo.UltimoRegistro = fecha;
                dispositivo.UltimoError = motivo;
            }
        }

        private static bool EsAmbienteProduccion(string? ambiente)
        {
            return string.Equals(ambiente, "production", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EsAmbienteDesarrollo(string? ambiente)
        {
            return string.Equals(ambiente, "development", StringComparison.OrdinalIgnoreCase);
        }
    }
}
