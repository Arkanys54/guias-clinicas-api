namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class GuardarAlgoritmoJsonEnBdRequestDto
    {
        public string Json { get; set; } = string.Empty;
        public bool SobrescribirVersionExistente { get; set; }
        public int? CategoriaId { get; set; }
    }

    public class GuardarDefinicionAlgoritmoEnBdRequestDto
    {
        public DefinicionAlgoritmoDto Definicion { get; set; } = new();
        public bool SobrescribirVersionExistente { get; set; }
        public int? CategoriaId { get; set; }
    }
}
