namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class DefinicionAlgoritmoDto
    {
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public string VersionClave { get; set; } = string.Empty;
        public int NumeroVersion { get; set; } = 1;
        public string Estado { get; set; } = EstadosDefinicionAlgoritmoMotor.Borrador;
        public string CategoriaClave { get; set; } = string.Empty;
        public string EvidenciaRef { get; set; }
        public string NodoInicioClave { get; set; } = string.Empty;
        public List<VariableInicialContextoDto> VariablesIniciales { get; set; } = new();
        public List<DefinicionNodoDto> Nodos { get; set; } = new();
    }

    public class VariableInicialContextoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
    }
}
