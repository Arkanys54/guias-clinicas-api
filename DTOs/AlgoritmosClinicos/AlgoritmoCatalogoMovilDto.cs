namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class AlgoritmoCatalogoMovilDto
    {
        public int Id { get; set; }
        public int VersionId { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; }
        public string CategoriaClave { get; set; }
        public string VersionClave { get; set; } = string.Empty;
        public int NumeroVersion { get; set; }
        public string EvidenciaRef { get; set; }
        public string Icono { get; set; }
    }
}
