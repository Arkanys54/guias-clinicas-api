namespace GuiasClinicasAPI.Options
{
    public class PushNotificationsOptions
    {
        public bool Habilitado { get; set; } = false;
        public string ProveedorPredeterminado { get; set; } = "expo";
        public string ExpoEndpoint { get; set; } = "https://exp.host/--/api/v2/push/send";
        public string ExpoReceiptsEndpoint { get; set; } = "https://exp.host/--/api/v2/push/getReceipts";
        public string? ExpoAccessToken { get; set; }
        public string AndroidChannelId { get; set; } = "alertas-clinicas";
        public int TtlSegundos { get; set; } = 3600;
        public string Prioridad { get; set; } = "high";
        public int IntervalReceiptsSegundos { get; set; } = 30;
    }
}
