using System.Text.Json;
using System.Text.Json.Serialization;
using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;

namespace GuiasClinicasAPI.Services
{
    public interface IAlgoritmoJsonService
    {
        string Serializar(DefinicionAlgoritmoDto definicion, bool indented = true);
        DefinicionAlgoritmoDto Deserializar(string json);
        JsonSerializerOptions CrearOpciones(bool indented = true);
    }

    public class AlgoritmoJsonService : IAlgoritmoJsonService
    {
        public string Serializar(DefinicionAlgoritmoDto definicion, bool indented = true)
        {
            return JsonSerializer.Serialize(definicion, CrearOpciones(indented));
        }

        public DefinicionAlgoritmoDto Deserializar(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("El JSON del algoritmo no puede estar vacío.", nameof(json));

            var definicion = JsonSerializer.Deserialize<DefinicionAlgoritmoDto>(json, CrearOpciones());
            if (definicion == null)
                throw new InvalidOperationException("No fue posible deserializar la definición del algoritmo.");

            return definicion;
        }

        public JsonSerializerOptions CrearOpciones(bool indented = true)
        {
            return new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = indented,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }
    }
}
