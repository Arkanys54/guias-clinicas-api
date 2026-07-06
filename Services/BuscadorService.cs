using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.DTOs;

namespace GuiasClinicasAPI.Services
{
    public interface IBuscadorService
    {
        Task<BusquedaResultadoDto> BuscarHallazgoYRecomendacionesAsync(string terminoBusqueda);
        Task<List<BusquedaResultadoDto>> BuscarMultiplesHallazgosAsync(string terminoBusqueda, int limite = 5);
        Task<List<SugerenciaHallazgoDto>> ObtenerSugerenciasAsync(string terminoParcial, int limite = 10);
    }

    public class BuscadorService : IBuscadorService
    {
        private readonly AppDbContext _context;

        public BuscadorService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Busca UN SOLO hallazgo (el más relevante) con búsqueda mejorada
        /// </summary>
        public async Task<BusquedaResultadoDto> BuscarHallazgoYRecomendacionesAsync(string terminoBusqueda)
        {
            if (string.IsNullOrWhiteSpace(terminoBusqueda))
                return null;

            var todosHallazgos = await _context.Hallazgos.ToListAsync();

            // Calcular relevancia usando múltiples métodos
            var hallazgosConRelevancia = todosHallazgos
                .Select(h => new
                {
                    Hallazgo = h,
                    Relevancia = CalcularRelevanciaAvanzada(
                        h.Nombre,
                        h.Descripcion,
                        terminoBusqueda
                    )
                })
                .Where(x => x.Relevancia > 0) // Filtrar resultados sin relevancia
                .OrderByDescending(x => x.Relevancia)
                .ToList();

            if (!hallazgosConRelevancia.Any())
                return null;

            var elMasRelevante = hallazgosConRelevancia.First();

            var resultado = await ObtenerRecomendacionesDelHallazgoAsync(
                elMasRelevante.Hallazgo.Id,
                elMasRelevante.Hallazgo.Nombre,
                elMasRelevante.Hallazgo.Descripcion,
                elMasRelevante.Relevancia
            );

            return resultado;
        }

        /// <summary>
        /// Busca MÚLTIPLES hallazgos con búsqueda mejorada
        /// </summary>
        public async Task<List<BusquedaResultadoDto>> BuscarMultiplesHallazgosAsync(string terminoBusqueda, int limite = 5)
        {
            if (string.IsNullOrWhiteSpace(terminoBusqueda))
                return new List<BusquedaResultadoDto>();

            if (limite < 1) limite = 1;
            if (limite > 50) limite = 50;

            var todosHallazgos = await _context.Hallazgos.ToListAsync();

            var hallazgosConRelevancia = todosHallazgos
                .Select(h => new
                {
                    Hallazgo = h,
                    Relevancia = CalcularRelevanciaAvanzada(
                        h.Nombre,
                        h.Descripcion,
                        terminoBusqueda
                    )
                })
                .Where(x => x.Relevancia > 0)
                .OrderByDescending(x => x.Relevancia)
                .Take(limite)
                .ToList();

            var listaResultados = new List<BusquedaResultadoDto>();

            foreach (var item in hallazgosConRelevancia)
            {
                var resultado = await ObtenerRecomendacionesDelHallazgoAsync(
                    item.Hallazgo.Id,
                    item.Hallazgo.Nombre,
                    item.Hallazgo.Descripcion,
                    item.Relevancia
                );

                listaResultados.Add(resultado);
            }

            return listaResultados;
        }

        /// <summary>
        /// NUEVO: Obtiene sugerencias en tiempo real mientras el usuario escribe
        /// </summary>
        public async Task<List<SugerenciaHallazgoDto>> ObtenerSugerenciasAsync(string terminoParcial, int limite = 10)
        {
            if (string.IsNullOrWhiteSpace(terminoParcial))
                return new List<SugerenciaHallazgoDto>();

            if (limite < 1) limite = 1;
            if (limite > 50) limite = 50;

            var todosHallazgos = await _context.Hallazgos.ToListAsync();

            var sugerenciasConRelevancia = todosHallazgos
                .Select(h => new
                {
                    Hallazgo = h,
                    Relevancia = CalcularRelevanciaAvanzada(
                        h.Nombre,
                        h.Descripcion,
                        terminoParcial
                    )
                })
                .Where(x => x.Relevancia > 0)
                .OrderByDescending(x => x.Relevancia)
                .Take(limite)
                .Select(x => new SugerenciaHallazgoDto
                {
                    HallazgoId = x.Hallazgo.Id,
                    HallazgoNombre = x.Hallazgo.Nombre,
                    HallazgoDescripcionResumida = ResumirTexto(x.Hallazgo.Descripcion, 100),
                    RelevanciaScore = x.Relevancia
                })
                .ToList();

            return sugerenciasConRelevancia;
        }

        /// <summary>
        /// Calcula relevancia AVANZADA usando múltiples estrategias:
        /// 1. Coincidencia exacta
        /// 2. Coincidencia al inicio
        /// 3. Fuzzy matching (Levenshtein)
        /// 4. Coincidencia de palabras individuales
        /// 5. Búsqueda semántica (palabras clave relacionadas)
        /// 6. Coincidencia en descripción
        /// </summary>
        private double CalcularRelevanciaAvanzada(string nombre, string descripcion, string termino)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(termino))
                return 0;

            double relevancia = 0;
            var nombreLower = nombre.ToLower();
            var terminoLower = termino.ToLower();
            var descripcionLower = descripcion?.ToLower() ?? string.Empty;

            // 1. COINCIDENCIA EXACTA (máxima relevancia)
            if (nombreLower == terminoLower)
                return 1000;

            // 2. COINCIDENCIA AL INICIO
            if (nombreLower.StartsWith(terminoLower))
                relevancia += 500;

            // 3. COINCIDENCIA PARCIAL EXACTA
            if (nombreLower.Contains(terminoLower))
                relevancia += 250;

            // 4. FUZZY MATCHING (Levenshtein) - tolera errores tipográficos
            double similaridad = CalcularSimilitudLevenshtein(nombreLower, terminoLower);
            if (similaridad > 0.7) // Más de 70% similar
                relevancia += (similaridad * 200);

            // 5. BÚSQUEDA POR PALABRAS INDIVIDUALES
            var palabrasNombre = nombre.Split(new[] { ' ', '-', '_', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            var palabrasTermino = termino.Split(new[] { ' ', '-', '_', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);

            // Contar palabras coincidentes
            int palabrasCoincidentes = 0;
            foreach (var palabraTermino in palabrasTermino)
            {
                foreach (var palabraNombre in palabrasNombre)
                {
                    if (palabraNombre.ToLower() == palabraTermino.ToLower())
                    {
                        palabrasCoincidentes++;
                        relevancia += 150;
                    }
                    else if (palabraNombre.ToLower().Contains(palabraTermino.ToLower()))
                    {
                        relevancia += 80;
                    }
                }
            }

            // 6. BÚSQUEDA EN DESCRIPCIÓN (menor peso)
            if (!string.IsNullOrEmpty(descripcionLower))
            {
                if (descripcionLower.Contains(terminoLower))
                    relevancia += 100;

                // Palabras del término en descripción
                foreach (var palabra in palabrasTermino)
                {
                    if (descripcionLower.Contains(palabra.ToLower()))
                        relevancia += 30;
                }
            }

            // 7. BÚSQUEDA SEMÁNTICA (sinónimos/términos relacionados)
            relevancia += CalcularRelevanciaSemantica(nombreLower, descripcionLower, terminoLower);

            return relevancia;
        }

        /// <summary>
        /// Calcula similitud usando la distancia de Levenshtein
        /// Retorna un valor entre 0 y 1, donde 1 es identidad total
        /// </summary>
        private double CalcularSimilitudLevenshtein(string s1, string s2)
        {
            int maxLength = Math.Max(s1.Length, s2.Length);
            if (maxLength == 0)
                return 1.0;

            int distancia = CalcularDistanciaLevenshtein(s1, s2);
            return 1.0 - ((double)distancia / maxLength);
        }

        /// <summary>
        /// Distancia de Levenshtein: número mínimo de ediciones (inserción, eliminación, sustitución)
        /// </summary>
        private int CalcularDistanciaLevenshtein(string s1, string s2)
        {
            var distances = new int[s1.Length + 1, s2.Length + 1];

            for (int i = 0; i <= s1.Length; i++)
                distances[i, 0] = i;

            for (int j = 0; j <= s2.Length; j++)
                distances[0, j] = j;

            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                    distances[i, j] = Math.Min(
                        Math.Min(
                            distances[i - 1, j] + 1,      // Eliminación
                            distances[i, j - 1] + 1),     // Inserción
                        distances[i - 1, j - 1] + cost    // Sustitución
                    );
                }
            }

            return distances[s1.Length, s2.Length];
        }

        /// <summary>
        /// Búsqueda semántica: detecta términos relacionados y sinónimos
        /// </summary>
        private double CalcularRelevanciaSemantica(string nombre, string descripcion, string termino)
        {
            double relevancia = 0;

            // Diccionario de sinónimos y términos relacionados
            var sinonimos = new Dictionary<string, List<string>>
            {
                { "cvv", new List<string> { "candidiasis", "vulvovaginal", "infección", "levadura" } },
                { "candidita", new List<string> { "candidiasis", "infección fúngica", "levadura" } },
                { "recurrente", new List<string> { "repetida", "múltiple", "episodios" } },
                { "severa", new List<string> { "grave", "severo", "significativa" } },
                { "fluconazol", new List<string> { "azol", "antifúngico", "triazol" } },
                { "resistencia", new List<string> { "resistente", "refractaria", "sin respuesta" } },
                { "glabrata", new List<string> { "candida", "no-albicans", "non-albicans" } },
                { "krusei", new List<string> { "candida", "no-albicans", "non-albicans" } },
                { "auris", new List<string> { "candida", "multiresistencia", "emergente" } }
            };

            // Buscar palabras del término en los sinónimos
            var palabrasTermino = termino.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var palabra in palabrasTermino)
            {
                var palabraLower = palabra.ToLower();

                // Buscar en sinónimos
                foreach (var kvp in sinonimos)
                {
                    if (kvp.Key.Contains(palabraLower) || palabraLower.Contains(kvp.Key))
                    {
                        foreach (var sinonimo in kvp.Value)
                        {
                            if (nombre.ToLower().Contains(sinonimo))
                                relevancia += 120;
                            if (descripcion.Contains(sinonimo))
                                relevancia += 60;
                        }
                    }
                }
            }

            return relevancia;
        }

        /// <summary>
        /// Obtiene las recomendaciones asociadas a un hallazgo específico
        /// </summary>
        private async Task<BusquedaResultadoDto> ObtenerRecomendacionesDelHallazgoAsync(
            int hallazgoId,
            string hallazgoNombre,
            string hallazgoDescripcion,
            double relevanciaScore)
        {
            var reglas = await _context.Reglas
                .Where(r => r.HallazgoId == hallazgoId)
                .ToListAsync();

            if (!reglas.Any())
            {
                return new BusquedaResultadoDto
                {
                    HallazgoId = hallazgoId,
                    HallazgoNombre = hallazgoNombre,
                    HallazgoDescripcion = hallazgoDescripcion,
                    RelevanciaScore = relevanciaScore,
                    Recomendaciones = new List<RecomendacionDetalleDto>()
                };
            }

            var recomendacionIds = reglas.Select(r => r.RecomendacionId).Distinct().ToList();

            var recomendaciones = await _context.Recomendaciones
                .Where(r => recomendacionIds.Contains(r.Id))
                .Include(r => r.GuiaClinica)
                .ToListAsync();

            var prioridadPorRecomendacion = reglas
                .GroupBy(r => r.RecomendacionId)
                .ToDictionary(g => g.Key, g => g.Max(r => r.Prioridad));

            var recomendacionesOrdenadas = recomendaciones
                .Select(r => new
                {
                    Recomendacion = r,
                    Prioridad = prioridadPorRecomendacion.ContainsKey(r.Id)
                        ? prioridadPorRecomendacion[r.Id]
                        : 0
                })
                .OrderByDescending(x => x.Prioridad)
                .ToList();

            var recomendacionesDto = recomendacionesOrdenadas
                .Select(rd => new RecomendacionDetalleDto
                {
                    RecomendacionId = rd.Recomendacion.Id,
                    Titulo = rd.Recomendacion.Titulo,
                    Texto = rd.Recomendacion.Texto,
                    Justificacion = rd.Recomendacion.Justificacion,
                    Prioridad = rd.Prioridad,
                    GuiaClinica = new GuiaClinicaDto
                    {
                        Id = rd.Recomendacion.GuiaClinica.Id,
                        Titulo = rd.Recomendacion.GuiaClinica.Titulo,
                        Descripcion = rd.Recomendacion.GuiaClinica.Descripcion,
                        EnlaceDocumento = rd.Recomendacion.GuiaClinica.EnlaceDocumento,
                        NivelEvidencia = rd.Recomendacion.GuiaClinica.NivelEvidencia,
                        FechaActualizacion = rd.Recomendacion.GuiaClinica.FechaActualizacion
                    }
                })
                .ToList();

            return new BusquedaResultadoDto
            {
                HallazgoId = hallazgoId,
                HallazgoNombre = hallazgoNombre,
                HallazgoDescripcion = hallazgoDescripcion,
                RelevanciaScore = relevanciaScore,
                Recomendaciones = recomendacionesDto
            };
        }

        /// <summary>
        /// Normaliza el término de búsqueda eliminando espacios extras
        /// </summary>
        private string NormalizarTermino(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return string.Empty;

            var normalizado = System.Text.RegularExpressions.Regex.Replace(termino.Trim(), @"\s+", " ");
            return normalizado;
        }

        /// <summary>
        /// Resume un texto a una longitud máxima
        /// </summary>
        private string ResumirTexto(string texto, int longitudMaxima)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            if (texto.Length <= longitudMaxima)
                return texto;

            return texto.Substring(0, longitudMaxima) + "...";
        }
    }
}