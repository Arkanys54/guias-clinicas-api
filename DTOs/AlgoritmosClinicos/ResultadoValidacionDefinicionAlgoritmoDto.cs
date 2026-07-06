namespace GuiasClinicasAPI.DTOs.AlgoritmosClinicos
{
    public class ResultadoValidacionDefinicionAlgoritmoDto
    {
        public List<HallazgoValidacionDefinicionAlgoritmoDto> Errores { get; set; } = new();
        public List<HallazgoValidacionDefinicionAlgoritmoDto> Advertencias { get; set; } = new();

        public bool EsValido => Errores.Count == 0;

        public void AgregarError(string codigo, string mensaje, string nodoClave = "", string ruta = "")
        {
            Errores.Add(new HallazgoValidacionDefinicionAlgoritmoDto
            {
                Codigo = codigo,
                Mensaje = mensaje,
                NodoClave = nodoClave,
                Ruta = ruta
            });
        }

        public void AgregarAdvertencia(string codigo, string mensaje, string nodoClave = "", string ruta = "")
        {
            Advertencias.Add(new HallazgoValidacionDefinicionAlgoritmoDto
            {
                Codigo = codigo,
                Mensaje = mensaje,
                NodoClave = nodoClave,
                Ruta = ruta
            });
        }
    }

    public class HallazgoValidacionDefinicionAlgoritmoDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public string NodoClave { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
    }
}
