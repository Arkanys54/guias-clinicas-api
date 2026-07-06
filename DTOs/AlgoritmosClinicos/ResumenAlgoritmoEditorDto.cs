namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class ResumenAlgoritmoEditorDto
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public string CategoriaNombre { get; set; }
        public string CategoriaClave { get; set; }
        public bool Activo { get; set; }
        public int TotalVersiones { get; set; }
        public List<ResumenVersionAlgoritmoEditorDto> Versiones { get; set; } = new();
    }

    public class ResumenVersionAlgoritmoEditorDto
    {
        public int Id { get; set; }
        public int NumeroVersion { get; set; }
        public string VersionClave { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaEstado { get; set; }
        public bool ValidacionCompleta { get; set; }
    }
}
