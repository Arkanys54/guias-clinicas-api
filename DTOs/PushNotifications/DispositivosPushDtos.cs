namespace GuiasClinicasAPI.DTOs.PushNotifications
{
    public class RegistrarDispositivoPushRequestDto
    {
        public string Token { get; set; }
        public string Plataforma { get; set; }
        public string? Proveedor { get; set; }
        public string? DispositivoId { get; set; }
        public string? NombreDispositivo { get; set; }
        public string? Modelo { get; set; }
        public string? SistemaOperativo { get; set; }
        public string? AppVersion { get; set; }
        public string? Ambiente { get; set; }
        public bool PermisosOtorgados { get; set; } = true;
    }

    public class DesactivarDispositivoPushRequestDto
    {
        public string Token { get; set; }
        public string? Motivo { get; set; }
    }

    public class ActualizarEstadoDispositivoPushRequestDto
    {
        public bool Activo { get; set; }
        public bool? PermisosOtorgados { get; set; }
    }

    public class DispositivoPushDto
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string Plataforma { get; set; }
        public string Proveedor { get; set; }
        public string? DispositivoId { get; set; }
        public string? NombreDispositivo { get; set; }
        public string? Modelo { get; set; }
        public string? SistemaOperativo { get; set; }
        public string? AppVersion { get; set; }
        public string Ambiente { get; set; }
        public bool PermisosOtorgados { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime UltimoRegistro { get; set; }
        public DateTime? UltimoEnvioExitoso { get; set; }
        public string? UltimoError { get; set; }
    }
}
