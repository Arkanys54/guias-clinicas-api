namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class ResultadoPersistenciaAlgoritmoDto
    {
        public bool Exito { get; set; }
        public string Codigo { get; set; } = "ok";
        public string Mensaje { get; set; } = string.Empty;
        public int? AlgoritmoId { get; set; }
        public int? VersionId { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string VersionClave { get; set; } = string.Empty;
        public bool AlgoritmoCreado { get; set; }
        public bool VersionCreada { get; set; }
        public bool VersionSobrescrita { get; set; }
        public ResultadoValidacionDefinicionAlgoritmoDto Validacion { get; set; } = new();
    }
}
