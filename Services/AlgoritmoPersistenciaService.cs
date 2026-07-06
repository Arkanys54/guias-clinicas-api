using System.Text.Json;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;
using GuiasClinicasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Services
{
    public interface IAlgoritmoPersistenciaService
    {
        Task<ResultadoPersistenciaAlgoritmoDto> GuardarDesdeJsonAsync(
            string json,
            int usuarioId,
            bool sobrescribirVersionExistente = false,
            int? categoriaId = null);

        Task<ResultadoPersistenciaAlgoritmoDto> GuardarDefinicionAsync(
            DefinicionAlgoritmoDto definicion,
            int usuarioId,
            bool sobrescribirVersionExistente = false,
            int? categoriaId = null);

        Task<DefinicionAlgoritmoDto?> ReconstruirVersionAsync(int versionId);

        Task<DefinicionAlgoritmoDto?> ReconstruirVersionAsync(int algoritmoId, int numeroVersion);

        Task<DefinicionAlgoritmoDto?> ReconstruirUltimaVersionAsync(int algoritmoId);
    }

    public class AlgoritmoPersistenciaService : IAlgoritmoPersistenciaService
    {
        private readonly AppDbContext _context;
        private readonly IAlgoritmoJsonService _jsonService;
        private readonly IValidadorDefinicionAlgoritmoService _validador;
        private readonly JsonSerializerOptions _jsonOptions;

        public AlgoritmoPersistenciaService(
            AppDbContext context,
            IAlgoritmoJsonService jsonService,
            IValidadorDefinicionAlgoritmoService validador)
        {
            _context = context;
            _jsonService = jsonService;
            _validador = validador;
            _jsonOptions = _jsonService.CrearOpciones();
        }

        public async Task<ResultadoPersistenciaAlgoritmoDto> GuardarDesdeJsonAsync(
            string json,
            int usuarioId,
            bool sobrescribirVersionExistente = false,
            int? categoriaId = null)
        {
            try
            {
                var definicion = _jsonService.Deserializar(json);
                return await GuardarDefinicionAsync(definicion, usuarioId, sobrescribirVersionExistente, categoriaId);
            }
            catch (Exception ex)
            {
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "json_invalido",
                    Mensaje = $"No fue posible deserializar el JSON del algoritmo. {ex.Message}"
                };
            }
        }

        public async Task<ResultadoPersistenciaAlgoritmoDto> GuardarDefinicionAsync(
            DefinicionAlgoritmoDto definicion,
            int usuarioId,
            bool sobrescribirVersionExistente = false,
            int? categoriaId = null)
        {
            if (definicion == null)
            {
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "definicion_nula",
                    Mensaje = "La definición del algoritmo es obligatoria."
                };
            }

            var validacion = _validador.Validar(definicion);
            if (!validacion.EsValido)
            {
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "validacion_fallida",
                    Mensaje = "La definición no pasó la validación estructural.",
                    Clave = definicion.Clave ?? string.Empty,
                    VersionClave = definicion.VersionClave ?? string.Empty,
                    Validacion = validacion
                };
            }

            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId && u.Activo);
            if (!usuarioExiste)
            {
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "usuario_invalido",
                    Mensaje = "El usuario autenticado no existe o está inactivo.",
                    Clave = definicion.Clave ?? string.Empty,
                    VersionClave = definicion.VersionClave ?? string.Empty,
                    Validacion = validacion
                };
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var categoria = await ResolverCategoriaAsync(definicion, categoriaId);
                var algoritmo = await BuscarAlgoritmoPorClaveAsync(definicion.Clave);

                var algoritmoCreado = false;
                if (algoritmo == null)
                {
                    algoritmo = new Algoritmos
                    {
                        Nombre = definicion.Nombre.Trim(),
                        Descripcion = Serializar(ConstruirMetadataAlgoritmo(definicion)),
                        CategoriaId = categoria.Id,
                        CreadoPorId = usuarioId,
                        FechaCreacion = DateTime.UtcNow,
                        Activo = !string.Equals(definicion.Estado, EstadosDefinicionAlgoritmoMotor.Deprecado, StringComparison.OrdinalIgnoreCase),
                        EvidenciaRef = definicion.EvidenciaRef
                    };

                    _context.Algoritmos.Add(algoritmo);
                    await _context.SaveChangesAsync();
                    algoritmoCreado = true;
                }
                else
                {
                    algoritmo.Nombre = definicion.Nombre.Trim();
                    algoritmo.Descripcion = Serializar(ConstruirMetadataAlgoritmo(definicion));
                    algoritmo.CategoriaId = categoria.Id;
                    algoritmo.Activo = !string.Equals(definicion.Estado, EstadosDefinicionAlgoritmoMotor.Deprecado, StringComparison.OrdinalIgnoreCase);
                    algoritmo.EvidenciaRef = definicion.EvidenciaRef;
                    await _context.SaveChangesAsync();
                }

                var versionExistente = BuscarVersionExistente(algoritmo, definicion);
                var versionSobrescrita = false;
                if (versionExistente != null)
                {
                    if (!sobrescribirVersionExistente)
                    {
                        await transaction.RollbackAsync();
                        return new ResultadoPersistenciaAlgoritmoDto
                        {
                            Exito = false,
                            Codigo = "version_duplicada",
                            Mensaje = "Ya existe una versión con ese número o con esa clave. Usa SobrescribirVersionExistente si deseas reemplazarla.",
                            AlgoritmoId = algoritmo.Id,
                            VersionId = versionExistente.Id,
                            Clave = definicion.Clave ?? string.Empty,
                            VersionClave = definicion.VersionClave ?? string.Empty,
                            AlgoritmoCreado = algoritmoCreado,
                            Validacion = validacion
                        };
                    }

                    var tieneSesiones = await _context.SesionesAlgoritmo.AnyAsync(s => s.VersionId == versionExistente.Id);
                    if (tieneSesiones)
                    {
                        await transaction.RollbackAsync();
                        return new ResultadoPersistenciaAlgoritmoDto
                        {
                            Exito = false,
                            Codigo = "version_con_sesiones",
                            Mensaje = "La versión ya tiene sesiones registradas y no puede sobrescribirse de forma segura.",
                            AlgoritmoId = algoritmo.Id,
                            VersionId = versionExistente.Id,
                            Clave = definicion.Clave ?? string.Empty,
                            VersionClave = definicion.VersionClave ?? string.Empty,
                            AlgoritmoCreado = algoritmoCreado,
                            Validacion = validacion
                        };
                    }

                    _context.VersionesAlgoritmo.Remove(versionExistente);
                    await _context.SaveChangesAsync();
                    versionSobrescrita = true;
                }

                var version = new VersionesAlgoritmo
                {
                    AlgoritmoId = algoritmo.Id,
                    NumeroVersion = definicion.NumeroVersion,
                    Estado = definicion.Estado,
                    FechaCreacion = DateTime.UtcNow,
                    FechaEstado = DateTime.UtcNow,
                    PublicadoPorId = string.Equals(definicion.Estado, EstadosDefinicionAlgoritmoMotor.Publicado, StringComparison.OrdinalIgnoreCase)
                        ? usuarioId
                        : null,
                    NotasCambio = Serializar(ConstruirMetadataVersion(definicion)),
                    ValidacionCompleta = validacion.EsValido,
                    ErroresValidacion = validacion.Errores.Count == 0
                        ? null
                        : Serializar(validacion.Errores)
                };

                _context.VersionesAlgoritmo.Add(version);
                await _context.SaveChangesAsync();

                _context.ValidacionesVersion.Add(new ValidacionesVersion
                {
                    VersionId = version.Id,
                    FechaValidacion = DateTime.UtcNow,
                    EsValida = validacion.EsValido,
                    Errores = validacion.Errores.Count == 0 ? null : Serializar(validacion.Errores),
                    Advertencias = validacion.Advertencias.Count == 0 ? null : Serializar(validacion.Advertencias)
                });

                await _context.SaveChangesAsync();

                await PersistirEstructuraVersionAsync(version, definicion);

                await transaction.CommitAsync();

                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = true,
                    Codigo = "ok",
                    Mensaje = "El algoritmo se guardó correctamente en la base de datos.",
                    AlgoritmoId = algoritmo.Id,
                    VersionId = version.Id,
                    Clave = definicion.Clave ?? string.Empty,
                    VersionClave = definicion.VersionClave ?? string.Empty,
                    AlgoritmoCreado = algoritmoCreado,
                    VersionCreada = true,
                    VersionSobrescrita = versionSobrescrita,
                    Validacion = validacion
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "db_update_error",
                    Mensaje = $"No fue posible guardar el algoritmo en la base de datos. {ex.GetBaseException().Message}",
                    Clave = definicion.Clave ?? string.Empty,
                    VersionClave = definicion.VersionClave ?? string.Empty,
                    Validacion = validacion
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoPersistenciaAlgoritmoDto
                {
                    Exito = false,
                    Codigo = "persistencia_error",
                    Mensaje = $"Ocurrió un error inesperado al persistir el algoritmo. {ex.Message}",
                    Clave = definicion.Clave ?? string.Empty,
                    VersionClave = definicion.VersionClave ?? string.Empty,
                    Validacion = validacion
                };
            }
        }

        public Task<DefinicionAlgoritmoDto?> ReconstruirVersionAsync(int versionId)
        {
            return ReconstruirVersionInternalAsync(q => q.FirstOrDefaultAsync(v => v.Id == versionId));
        }

        public Task<DefinicionAlgoritmoDto?> ReconstruirVersionAsync(int algoritmoId, int numeroVersion)
        {
            return ReconstruirVersionInternalAsync(q => q.FirstOrDefaultAsync(v =>
                v.AlgoritmoId == algoritmoId &&
                v.NumeroVersion == numeroVersion));
        }

        public Task<DefinicionAlgoritmoDto?> ReconstruirUltimaVersionAsync(int algoritmoId)
        {
            return ReconstruirVersionInternalAsync(q => q
                .Where(v => v.AlgoritmoId == algoritmoId)
                .OrderByDescending(v => v.NumeroVersion)
                .FirstOrDefaultAsync());
        }

        private async Task<DefinicionAlgoritmoDto?> ReconstruirVersionInternalAsync(
            Func<IQueryable<VersionesAlgoritmo>, Task<VersionesAlgoritmo?>> resolver)
        {
            var query = _context.VersionesAlgoritmo
                .AsNoTracking()
                .AsSplitQuery()
                .Include(v => v.Algoritmo)
                    .ThenInclude(a => a.Categoria)
                .Include(v => v.Nodos)
                    .ThenInclude(n => n.Opciones)
                .Include(v => v.Nodos)
                    .ThenInclude(n => n.TransicionesOrigen)
                .Include(v => v.Nodos)
                    .ThenInclude(n => n.BloquesContenido)
                .Include(v => v.Nodos)
                    .ThenInclude(n => n.Reglas);

            var version = await resolver(query);
            if (version == null)
                return null;

            var metadataAlgoritmo = ObtenerMetadataAlgoritmo(version.Algoritmo);
            var metadataVersion = ObtenerMetadataVersion(version);

            var nodosOrdenados = version.Nodos
                .OrderBy(n => n.OrdenVisual ?? int.MaxValue)
                .ThenBy(n => n.Id)
                .ToList();

            var nodosDtoPorId = new Dictionary<int, DefinicionNodoDto>();
            foreach (var nodo in nodosOrdenados)
            {
                var dto = DeserializarNodo(nodo);
                SincronizarNodoBase(dto, nodo);
                nodosDtoPorId[nodo.Id] = dto;
            }

            var clavePorId = nodosDtoPorId.ToDictionary(
                kvp => kvp.Key,
                kvp => string.IsNullOrWhiteSpace(kvp.Value.Clave) ? $"nodo_{kvp.Key}" : kvp.Value.Clave,
                EqualityComparer<int>.Default);

            foreach (var kvp in clavePorId)
            {
                nodosDtoPorId[kvp.Key].Clave = kvp.Value;
            }

            foreach (var nodo in nodosOrdenados)
            {
                HidratarNodoDesdeRelaciones(nodosDtoPorId[nodo.Id], nodo, clavePorId);
            }

            var nodoInicioClave = metadataVersion.NodoInicioClave;
            if (string.IsNullOrWhiteSpace(nodoInicioClave))
            {
                var nodoInicio = nodosOrdenados.FirstOrDefault(n => n.EsInicio);
                nodoInicioClave = nodoInicio != null && clavePorId.TryGetValue(nodoInicio.Id, out var claveInicio)
                    ? claveInicio
                    : nodosDtoPorId.Values.FirstOrDefault()?.Clave ?? string.Empty;
            }

            return new DefinicionAlgoritmoDto
            {
                Clave = string.IsNullOrWhiteSpace(metadataAlgoritmo.Clave)
                    ? Slugify(version.Algoritmo.Nombre)
                    : metadataAlgoritmo.Clave,
                Nombre = version.Algoritmo.Nombre,
                Descripcion = metadataAlgoritmo.Descripcion,
                VersionClave = string.IsNullOrWhiteSpace(metadataVersion.VersionClave)
                    ? $"v{version.NumeroVersion}"
                    : metadataVersion.VersionClave,
                NumeroVersion = version.NumeroVersion,
                Estado = version.Estado,
                CategoriaClave = string.IsNullOrWhiteSpace(metadataAlgoritmo.CategoriaClave)
                    ? version.Algoritmo.Categoria?.Nombre ?? string.Empty
                    : metadataAlgoritmo.CategoriaClave,
                EvidenciaRef = string.IsNullOrWhiteSpace(metadataAlgoritmo.EvidenciaRef)
                    ? version.Algoritmo.EvidenciaRef
                    : metadataAlgoritmo.EvidenciaRef,
                NodoInicioClave = nodoInicioClave,
                VariablesIniciales = metadataVersion.VariablesIniciales ?? new List<VariableInicialContextoDto>(),
                Nodos = nodosOrdenados.Select(n => nodosDtoPorId[n.Id]).ToList()
            };
        }

        private async Task PersistirEstructuraVersionAsync(VersionesAlgoritmo version, DefinicionAlgoritmoDto definicion)
        {
            var nodosPorClave = new Dictionary<string, Nodos>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < definicion.Nodos.Count; i++)
            {
                var nodo = definicion.Nodos[i];

                var entidad = new Nodos
                {
                    VersionId = version.Id,
                    Tipo = nodo.Tipo,
                    Nombre = nodo.Nombre,
                    Descripcion = nodo.Descripcion,
                    Contenido = SerializarNodo(nodo),
                    EsInicio = string.Equals(definicion.NodoInicioClave, nodo.Clave, StringComparison.OrdinalIgnoreCase),
                    EsTerminal = nodo.EsTerminal,
                    OrdenVisual = nodo.OrdenVisual ?? (i + 1),
                    PosicionX = nodo.Posicion?.X,
                    PosicionY = nodo.Posicion?.Y,
                    Icono = nodo.Icono,
                    Color = nodo.Color
                };

                _context.Nodos.Add(entidad);
                nodosPorClave[nodo.Clave] = entidad;
            }

            await _context.SaveChangesAsync();

            var opcionesPorClaveCompuesta = new Dictionary<string, OpcionesNodo>(StringComparer.OrdinalIgnoreCase);
            foreach (var nodo in definicion.Nodos)
            {
                switch (nodo)
                {
                    case NodoSingleChoiceDefinicionDto singleChoice:
                        AgregarOpciones(singleChoice.Clave, singleChoice.Opciones, nodosPorClave, opcionesPorClaveCompuesta);
                        break;
                    case NodoMultiChoiceDefinicionDto multiChoice:
                        AgregarOpciones(multiChoice.Clave, multiChoice.Opciones, nodosPorClave, opcionesPorClaveCompuesta);
                        break;
                }
            }

            await _context.SaveChangesAsync();

            foreach (var nodo in definicion.Nodos)
            {
                var nodoDb = nodosPorClave[nodo.Clave];

                switch (nodo)
                {
                    case NodoSingleChoiceDefinicionDto singleChoice:
                        PersistirTransicionesSingleChoice(singleChoice, nodosPorClave, opcionesPorClaveCompuesta);
                        break;
                    case NodoMultiChoiceDefinicionDto multiChoice:
                        PersistirTransicionSimple(nodoDb.Id, multiChoice.NodoSiguienteClave, nodosPorClave, "simple");
                        break;
                    case NodoNumericInputDefinicionDto numericInput:
                        PersistirTransicionSimple(nodoDb.Id, numericInput.NodoSiguienteClave, nodosPorClave, "simple");
                        break;
                    case NodoDateInputDefinicionDto dateInput:
                        PersistirTransicionSimple(nodoDb.Id, dateInput.NodoSiguienteClave, nodosPorClave, "simple");
                        break;
                    case NodoBooleanDefinicionDto booleanNode:
                        PersistirTransicionBoolean(nodoDb.Id, booleanNode.NodoDestinoVerdaderoClave, nodosPorClave, "boolean_true", booleanNode.EtiquetaVerdadero);
                        PersistirTransicionBoolean(nodoDb.Id, booleanNode.NodoDestinoFalsoClave, nodosPorClave, "boolean_false", booleanNode.EtiquetaFalso);
                        break;
                    case NodoTextInputDefinicionDto textInput:
                        PersistirTransicionSimple(nodoDb.Id, textInput.NodoSiguienteClave, nodosPorClave, "simple");
                        break;
                    case NodoComputedDefinicionDto computedNode:
                        PersistirTransicionSimple(nodoDb.Id, computedNode.NodoSiguienteClave, nodosPorClave, "simple");
                        break;
                    case NodoDecisionDefinicionDto decisionNode:
                        PersistirReglasDecision(nodoDb.Id, decisionNode, nodosPorClave);
                        PersistirTransicionSimple(nodoDb.Id, decisionNode.NodoDestinoPorDefectoClave, nodosPorClave, "default");
                        break;
                    case NodoResultDefinicionDto resultNode:
                        PersistirBloques(nodoDb.Id, resultNode.Bloques);
                        PersistirAccionSalida(nodoDb.Id, resultNode.Accion, definicion.NodoInicioClave, nodosPorClave);
                        break;
                    case NodoInfoDefinicionDto infoNode:
                        PersistirBloques(nodoDb.Id, infoNode.Bloques);
                        PersistirAccionSalida(nodoDb.Id, infoNode.Accion, definicion.NodoInicioClave, nodosPorClave);
                        break;
                    case NodoAlertDefinicionDto alertNode:
                        PersistirBloques(nodoDb.Id, alertNode.Bloques);
                        PersistirAccionSalida(nodoDb.Id, alertNode.Accion, definicion.NodoInicioClave, nodosPorClave);
                        break;
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task<Categorias> ResolverCategoriaAsync(DefinicionAlgoritmoDto definicion, int? categoriaId)
        {
            if (categoriaId.HasValue)
            {
                var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == categoriaId.Value && c.Activa);
                if (categoria == null)
                    throw new InvalidOperationException("La categoría indicada no existe o está inactiva.");

                return categoria;
            }

            if (string.IsNullOrWhiteSpace(definicion.CategoriaClave))
                throw new InvalidOperationException("La definición debe incluir una categoría o debes enviar CategoriaId.");

            var nombreCategoria = HumanizarClave(definicion.CategoriaClave);
            var categoriaExistente = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Activa && c.Nombre.ToLower() == nombreCategoria.ToLower());

            if (categoriaExistente != null)
                return categoriaExistente;

            var categoriaNueva = new Categorias
            {
                Nombre = nombreCategoria.Length > 100 ? nombreCategoria[..100] : nombreCategoria,
                Descripcion = $"Categoría creada automáticamente para el motor de algoritmos clínicos desde la clave '{definicion.CategoriaClave}'.",
                Activa = true
            };

            _context.Categorias.Add(categoriaNueva);
            await _context.SaveChangesAsync();

            return categoriaNueva;
        }

        private async Task<Algoritmos?> BuscarAlgoritmoPorClaveAsync(string clave)
        {
            var algoritmos = await _context.Algoritmos
                .Include(a => a.Versiones)
                .ToListAsync();

            return algoritmos.FirstOrDefault(a =>
                string.Equals(ObtenerMetadataAlgoritmo(a).Clave, clave, StringComparison.OrdinalIgnoreCase));
        }

        private VersionesAlgoritmo? BuscarVersionExistente(Algoritmos algoritmo, DefinicionAlgoritmoDto definicion)
        {
            return algoritmo.Versiones.FirstOrDefault(v =>
            {
                var metadata = ObtenerMetadataVersion(v);
                return v.NumeroVersion == definicion.NumeroVersion ||
                       (!string.IsNullOrWhiteSpace(metadata.VersionClave) &&
                        string.Equals(metadata.VersionClave, definicion.VersionClave, StringComparison.OrdinalIgnoreCase));
            });
        }

        private DefinicionNodoDto DeserializarNodo(Nodos nodo)
        {
            if (!string.IsNullOrWhiteSpace(nodo.Contenido))
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<DefinicionNodoDto>(nodo.Contenido, _jsonOptions);
                    if (dto != null)
                        return dto;
                }
                catch
                {
                }
            }

            return CrearNodoVacio(nodo.Tipo);
        }

        private void SincronizarNodoBase(DefinicionNodoDto dto, Nodos nodo)
        {
            dto.Nombre = nodo.Nombre;
            dto.Descripcion = nodo.Descripcion;
            dto.Icono = nodo.Icono;
            dto.Color = nodo.Color;
            dto.OrdenVisual = nodo.OrdenVisual;
            dto.Posicion = new PosicionNodoDto
            {
                X = nodo.PosicionX ?? 0,
                Y = nodo.PosicionY ?? 0
            };
            dto.EsTerminal = nodo.EsTerminal;

            if (string.IsNullOrWhiteSpace(dto.Clave))
                dto.Clave = $"nodo_{nodo.Id}";
        }

        private void HidratarNodoDesdeRelaciones(
            DefinicionNodoDto dto,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId)
        {
            switch (dto)
            {
                case NodoSingleChoiceDefinicionDto singleChoice:
                    HidratarSingleChoice(singleChoice, nodo, clavePorId);
                    break;
                case NodoMultiChoiceDefinicionDto multiChoice:
                    HidratarMultiChoice(multiChoice, nodo, clavePorId);
                    break;
                case NodoNumericInputDefinicionDto numericInput:
                    numericInput.NodoSiguienteClave = ObtenerClaveTransicionSimple(nodo, clavePorId, numericInput.NodoSiguienteClave);
                    break;
                case NodoDateInputDefinicionDto dateInput:
                    dateInput.NodoSiguienteClave = ObtenerClaveTransicionSimple(nodo, clavePorId, dateInput.NodoSiguienteClave);
                    break;
                case NodoBooleanDefinicionDto booleanNode:
                    HidratarBoolean(booleanNode, nodo, clavePorId);
                    break;
                case NodoTextInputDefinicionDto textInput:
                    textInput.NodoSiguienteClave = ObtenerClaveTransicionSimple(nodo, clavePorId, textInput.NodoSiguienteClave);
                    break;
                case NodoComputedDefinicionDto computedNode:
                    computedNode.NodoSiguienteClave = ObtenerClaveTransicionSimple(nodo, clavePorId, computedNode.NodoSiguienteClave);
                    break;
                case NodoDecisionDefinicionDto decisionNode:
                    HidratarDecision(decisionNode, nodo, clavePorId);
                    break;
                case NodoResultDefinicionDto resultNode:
                    resultNode.Bloques = ReconstruirBloques(nodo, resultNode.Bloques);
                    resultNode.Accion = ReconstruirAccionSalida(resultNode.Accion, nodo, clavePorId, resultNode.EsTerminal);
                    break;
                case NodoInfoDefinicionDto infoNode:
                    infoNode.Bloques = ReconstruirBloques(nodo, infoNode.Bloques);
                    infoNode.Accion = ReconstruirAccionSalida(infoNode.Accion, nodo, clavePorId, infoNode.EsTerminal);
                    break;
                case NodoAlertDefinicionDto alertNode:
                    alertNode.Bloques = ReconstruirBloques(nodo, alertNode.Bloques);
                    alertNode.Accion = ReconstruirAccionSalida(alertNode.Accion, nodo, clavePorId, alertNode.EsTerminal);
                    break;
            }
        }

        private void AgregarOpciones(
            string nodoClave,
            IEnumerable<OpcionNodoDefinicionDto> opciones,
            IReadOnlyDictionary<string, Nodos> nodosPorClave,
            IDictionary<string, OpcionesNodo> opcionesPorClaveCompuesta)
        {
            if (!nodosPorClave.TryGetValue(nodoClave, out var nodo))
                return;

            foreach (var opcion in opciones)
            {
                var entidad = new OpcionesNodo
                {
                    NodoId = nodo.Id,
                    Etiqueta = opcion.Etiqueta,
                    Valor = opcion.Valor,
                    Descripcion = opcion.Descripcion,
                    Icono = opcion.Icono,
                    Color = opcion.Color,
                    Orden = opcion.Orden <= 0 ? 1 : opcion.Orden,
                    PuntosAsignados = opcion.PuntosAsignados
                };

                _context.OpcionesNodo.Add(entidad);
                opcionesPorClaveCompuesta[ConstruirClaveOpcion(nodoClave, opcion.Valor)] = entidad;
            }
        }

        private void PersistirTransicionesSingleChoice(
            NodoSingleChoiceDefinicionDto nodo,
            IReadOnlyDictionary<string, Nodos> nodosPorClave,
            IReadOnlyDictionary<string, OpcionesNodo> opcionesPorClaveCompuesta)
        {
            if (!nodosPorClave.TryGetValue(nodo.Clave, out var origen))
                return;

            foreach (var opcion in nodo.Opciones)
            {
                if (string.IsNullOrWhiteSpace(opcion.NodoDestinoClave) ||
                    !nodosPorClave.TryGetValue(opcion.NodoDestinoClave, out var destino))
                    continue;

                opcionesPorClaveCompuesta.TryGetValue(ConstruirClaveOpcion(nodo.Clave, opcion.Valor), out var opcionDb);

                _context.Transiciones.Add(new Transiciones
                {
                    NodoOrigen = origen.Id,
                    NodoDestino = destino.Id,
                    TipoTransicion = "option",
                    OpcionId = opcionDb?.Id,
                    Prioridad = opcion.Orden <= 0 ? 1 : opcion.Orden,
                    Descripcion = opcion.Descripcion
                });
            }
        }

        private void PersistirTransicionSimple(
            int nodoOrigenId,
            string nodoDestinoClave,
            IReadOnlyDictionary<string, Nodos> nodosPorClave,
            string tipoTransicion)
        {
            if (string.IsNullOrWhiteSpace(nodoDestinoClave) ||
                !nodosPorClave.TryGetValue(nodoDestinoClave, out var destino))
                return;

            _context.Transiciones.Add(new Transiciones
            {
                NodoOrigen = nodoOrigenId,
                NodoDestino = destino.Id,
                TipoTransicion = tipoTransicion,
                Prioridad = 1
            });
        }

        private void PersistirTransicionBoolean(
            int nodoOrigenId,
            string nodoDestinoClave,
            IReadOnlyDictionary<string, Nodos> nodosPorClave,
            string tipoTransicion,
            string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(nodoDestinoClave) ||
                !nodosPorClave.TryGetValue(nodoDestinoClave, out var destino))
                return;

            _context.Transiciones.Add(new Transiciones
            {
                NodoOrigen = nodoOrigenId,
                NodoDestino = destino.Id,
                TipoTransicion = tipoTransicion,
                Prioridad = 1,
                Descripcion = descripcion
            });
        }

        private void PersistirAccionSalida(
            int nodoOrigenId,
            AccionNodoDto? accion,
            string nodoInicioClave,
            IReadOnlyDictionary<string, Nodos> nodosPorClave)
        {
            if (accion == null || string.IsNullOrWhiteSpace(accion.Accion))
                return;

            if (string.Equals(accion.Accion, AccionesNodoMotorAlgoritmos.Finish, StringComparison.OrdinalIgnoreCase))
                return;

            var destinoClave = accion.NodoDestinoClave;
            if (string.Equals(accion.Accion, AccionesNodoMotorAlgoritmos.Restart, StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrWhiteSpace(destinoClave))
            {
                destinoClave = nodoInicioClave;
            }

            if (string.IsNullOrWhiteSpace(destinoClave) ||
                !nodosPorClave.TryGetValue(destinoClave, out var destino))
                return;

            _context.Transiciones.Add(new Transiciones
            {
                NodoOrigen = nodoOrigenId,
                NodoDestino = destino.Id,
                TipoTransicion = accion.Accion,
                Prioridad = 1,
                Descripcion = accion.Etiqueta
            });
        }

        private void PersistirBloques(int nodoId, IEnumerable<BloqueContenidoDefinicionDto> bloques)
        {
            foreach (var bloque in bloques)
            {
                _context.BloquesContenido.Add(new BloquesContenido
                {
                    NodoId = nodoId,
                    Tipo = bloque.Tipo,
                    Contenido = bloque.Contenido,
                    Condicion = bloque.Condicion == null ? null : Serializar(bloque.Condicion),
                    Orden = bloque.Orden <= 0 ? 1 : bloque.Orden,
                    ColorFondo = bloque.ColorFondo,
                    Icono = bloque.Icono
                });
            }
        }

        private void PersistirReglasDecision(
            int nodoId,
            NodoDecisionDefinicionDto nodo,
            IReadOnlyDictionary<string, Nodos> nodosPorClave)
        {
            foreach (var regla in nodo.Reglas)
            {
                if (string.IsNullOrWhiteSpace(regla.NodoDestinoClave) ||
                    !nodosPorClave.TryGetValue(regla.NodoDestinoClave, out var destino))
                    continue;

                _context.ReglasLogica.Add(new ReglasLogica
                {
                    NodoId = nodoId,
                    Prioridad = regla.Prioridad <= 0 ? 1 : regla.Prioridad,
                    Condicion = regla.Condicion == null ? "{}" : Serializar(regla.Condicion),
                    NodoDestino = destino.Id,
                    Descripcion = regla.Descripcion
                });
            }
        }

        private void HidratarSingleChoice(
            NodoSingleChoiceDefinicionDto dto,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId)
        {
            if (nodo.Opciones.Count == 0)
                return;

            var opcionesPayload = dto.Opciones
                .Where(o => !string.IsNullOrWhiteSpace(o.Valor))
                .ToDictionary(o => o.Valor, StringComparer.OrdinalIgnoreCase);

            dto.Opciones = nodo.Opciones
                .OrderBy(o => o.Orden)
                .ThenBy(o => o.Id)
                .Select(o =>
                {
                    opcionesPayload.TryGetValue(o.Valor, out var payload);
                    var transicion = nodo.TransicionesOrigen
                        .Where(t => t.OpcionId == o.Id)
                        .OrderBy(t => t.Prioridad)
                        .FirstOrDefault();

                    return new OpcionNodoDefinicionDto
                    {
                        Valor = o.Valor,
                        Etiqueta = o.Etiqueta,
                        Descripcion = o.Descripcion ?? payload?.Descripcion,
                        Icono = o.Icono ?? payload?.Icono,
                        Color = o.Color ?? payload?.Color,
                        Orden = o.Orden,
                        PuntosAsignados = o.PuntosAsignados ?? payload?.PuntosAsignados,
                        NodoDestinoClave = transicion != null && clavePorId.TryGetValue(transicion.NodoDestino, out var destino)
                            ? destino
                            : payload?.NodoDestinoClave ?? string.Empty
                    };
                })
                .ToList();
        }

        private void HidratarMultiChoice(
            NodoMultiChoiceDefinicionDto dto,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId)
        {
            if (nodo.Opciones.Count > 0)
            {
                var opcionesPayload = dto.Opciones
                    .Where(o => !string.IsNullOrWhiteSpace(o.Valor))
                    .ToDictionary(o => o.Valor, StringComparer.OrdinalIgnoreCase);

                dto.Opciones = nodo.Opciones
                    .OrderBy(o => o.Orden)
                    .ThenBy(o => o.Id)
                    .Select(o =>
                    {
                        opcionesPayload.TryGetValue(o.Valor, out var payload);
                        return new OpcionNodoDefinicionDto
                        {
                            Valor = o.Valor,
                            Etiqueta = o.Etiqueta,
                            Descripcion = o.Descripcion ?? payload?.Descripcion,
                            Icono = o.Icono ?? payload?.Icono,
                            Color = o.Color ?? payload?.Color,
                            Orden = o.Orden,
                            PuntosAsignados = o.PuntosAsignados ?? payload?.PuntosAsignados
                        };
                    })
                    .ToList();
            }

            dto.NodoSiguienteClave = ObtenerClaveTransicionSimple(nodo, clavePorId, dto.NodoSiguienteClave);
        }

        private void HidratarBoolean(
            NodoBooleanDefinicionDto dto,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId)
        {
            var transicionTrue = nodo.TransicionesOrigen
                .FirstOrDefault(t => string.Equals(t.TipoTransicion, "boolean_true", StringComparison.OrdinalIgnoreCase));
            var transicionFalse = nodo.TransicionesOrigen
                .FirstOrDefault(t => string.Equals(t.TipoTransicion, "boolean_false", StringComparison.OrdinalIgnoreCase));

            if (transicionTrue != null && clavePorId.TryGetValue(transicionTrue.NodoDestino, out var destinoTrue))
                dto.NodoDestinoVerdaderoClave = destinoTrue;

            if (transicionFalse != null && clavePorId.TryGetValue(transicionFalse.NodoDestino, out var destinoFalse))
                dto.NodoDestinoFalsoClave = destinoFalse;
        }

        private void HidratarDecision(
            NodoDecisionDefinicionDto dto,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId)
        {
            dto.Reglas = nodo.Reglas
                .OrderBy(r => r.Prioridad)
                .ThenBy(r => r.Id)
                .Select(r => new ReglaDecisionDefinicionDto
                {
                    Prioridad = r.Prioridad,
                    Descripcion = r.Descripcion,
                    NodoDestinoClave = clavePorId.TryGetValue(r.NodoDestino, out var destino)
                        ? destino
                        : string.Empty,
                    Condicion = DeserializarCondicion(r.Condicion)
                })
                .ToList();

            var transicionDefault = nodo.TransicionesOrigen
                .FirstOrDefault(t => string.Equals(t.TipoTransicion, "default", StringComparison.OrdinalIgnoreCase));

            if (transicionDefault != null && clavePorId.TryGetValue(transicionDefault.NodoDestino, out var destinoDefault))
                dto.NodoDestinoPorDefectoClave = destinoDefault;
        }

        private List<BloqueContenidoDefinicionDto> ReconstruirBloques(
            Nodos nodo,
            List<BloqueContenidoDefinicionDto> bloquesPayload)
        {
            if (nodo.BloquesContenido.Count == 0)
                return bloquesPayload;

            var bloquesOrdenadosPayload = bloquesPayload
                .OrderBy(b => b.Orden)
                .ToList();

            return nodo.BloquesContenido
                .OrderBy(b => b.Orden)
                .ThenBy(b => b.Id)
                .Select(bloque =>
                {
                    var payload = bloquesOrdenadosPayload.FirstOrDefault(p => p.Orden == bloque.Orden)
                        ?? bloquesOrdenadosPayload.ElementAtOrDefault(bloque.Orden - 1);

                    return new BloqueContenidoDefinicionDto
                    {
                        Tipo = bloque.Tipo,
                        Titulo = payload?.Titulo,
                        Contenido = bloque.Contenido,
                        Condicion = DeserializarCondicion(bloque.Condicion) ?? payload?.Condicion,
                        Orden = bloque.Orden,
                        Icono = bloque.Icono ?? payload?.Icono,
                        ColorFondo = bloque.ColorFondo ?? payload?.ColorFondo
                    };
                })
                .ToList();
        }

        private AccionNodoDto ReconstruirAccionSalida(
            AccionNodoDto? accionPayload,
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId,
            bool esTerminal)
        {
            var accion = accionPayload ?? new AccionNodoDto();
            var transicion = nodo.TransicionesOrigen
                .Where(t => t.OpcionId == null &&
                            !string.Equals(t.TipoTransicion, "default", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(t.TipoTransicion, "boolean_true", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(t.TipoTransicion, "boolean_false", StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Prioridad)
                .ThenBy(t => t.Id)
                .FirstOrDefault();

            if (transicion != null && clavePorId.TryGetValue(transicion.NodoDestino, out var destino))
            {
                accion.Accion = MapearAccionDesdeTipoTransicion(transicion.TipoTransicion);
                accion.NodoDestinoClave = destino;
                if (string.IsNullOrWhiteSpace(accion.Etiqueta))
                    accion.Etiqueta = transicion.Descripcion ?? "Siguiente";
            }
            else if (esTerminal)
            {
                accion.Accion = AccionesNodoMotorAlgoritmos.Finish;
                accion.NodoDestinoClave = string.Empty;
                if (string.IsNullOrWhiteSpace(accion.Etiqueta))
                    accion.Etiqueta = "Finalizar";
            }

            return accion;
        }

        private string ObtenerClaveTransicionSimple(
            Nodos nodo,
            IReadOnlyDictionary<int, string> clavePorId,
            string? valorActual)
        {
            var transicion = nodo.TransicionesOrigen
                .Where(t => t.OpcionId == null &&
                            !string.Equals(t.TipoTransicion, "default", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(t.TipoTransicion, "boolean_true", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(t.TipoTransicion, "boolean_false", StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Prioridad)
                .ThenBy(t => t.Id)
                .FirstOrDefault();

            if (transicion == null)
                return valorActual ?? string.Empty;

            return clavePorId.TryGetValue(transicion.NodoDestino, out var destino)
                ? destino
                : valorActual ?? string.Empty;
        }

        private CondicionDto? DeserializarCondicion(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<CondicionDto>(json, _jsonOptions);
            }
            catch
            {
                return null;
            }
        }

        private string SerializarNodo(DefinicionNodoDto nodo)
        {
            return JsonSerializer.Serialize<DefinicionNodoDto>(nodo, _jsonOptions);
        }

        private string Serializar<T>(T objeto)
        {
            return JsonSerializer.Serialize(objeto, _jsonOptions);
        }

        private static AlgoritmoPersistenciaMetadataDbDto ConstruirMetadataAlgoritmo(DefinicionAlgoritmoDto definicion)
        {
            return new AlgoritmoPersistenciaMetadataDbDto
            {
                Formato = "editor_v1",
                Clave = definicion.Clave,
                Descripcion = definicion.Descripcion,
                CategoriaClave = definicion.CategoriaClave,
                EvidenciaRef = definicion.EvidenciaRef
            };
        }

        private static VersionPersistenciaMetadataDbDto ConstruirMetadataVersion(DefinicionAlgoritmoDto definicion)
        {
            return new VersionPersistenciaMetadataDbDto
            {
                Formato = "editor_v1",
                VersionClave = definicion.VersionClave,
                NodoInicioClave = definicion.NodoInicioClave,
                VariablesIniciales = definicion.VariablesIniciales ?? new List<VariableInicialContextoDto>()
            };
        }

        private AlgoritmoPersistenciaMetadataDbDto ObtenerMetadataAlgoritmo(Algoritmos algoritmo)
        {
            if (string.IsNullOrWhiteSpace(algoritmo.Descripcion))
            {
                return new AlgoritmoPersistenciaMetadataDbDto
                {
                    Clave = Slugify(algoritmo.Nombre),
                    EvidenciaRef = algoritmo.EvidenciaRef
                };
            }

            try
            {
                var metadata = JsonSerializer.Deserialize<AlgoritmoPersistenciaMetadataDbDto>(algoritmo.Descripcion, _jsonOptions);
                if (metadata != null)
                {
                    metadata.Clave = string.IsNullOrWhiteSpace(metadata.Clave) ? Slugify(algoritmo.Nombre) : metadata.Clave;
                    metadata.EvidenciaRef ??= algoritmo.EvidenciaRef;
                    return metadata;
                }
            }
            catch
            {
            }

            return new AlgoritmoPersistenciaMetadataDbDto
            {
                Clave = Slugify(algoritmo.Nombre),
                Descripcion = algoritmo.Descripcion,
                EvidenciaRef = algoritmo.EvidenciaRef
            };
        }

        private VersionPersistenciaMetadataDbDto ObtenerMetadataVersion(VersionesAlgoritmo version)
        {
            if (string.IsNullOrWhiteSpace(version.NotasCambio))
            {
                return new VersionPersistenciaMetadataDbDto
                {
                    VersionClave = $"v{version.NumeroVersion}",
                    VariablesIniciales = new List<VariableInicialContextoDto>()
                };
            }

            try
            {
                var metadata = JsonSerializer.Deserialize<VersionPersistenciaMetadataDbDto>(version.NotasCambio, _jsonOptions);
                if (metadata != null)
                {
                    metadata.VersionClave = string.IsNullOrWhiteSpace(metadata.VersionClave)
                        ? $"v{version.NumeroVersion}"
                        : metadata.VersionClave;
                    metadata.VariablesIniciales ??= new List<VariableInicialContextoDto>();
                    return metadata;
                }
            }
            catch
            {
            }

            return new VersionPersistenciaMetadataDbDto
            {
                VersionClave = $"v{version.NumeroVersion}",
                VariablesIniciales = new List<VariableInicialContextoDto>()
            };
        }

        private static DefinicionNodoDto CrearNodoVacio(string tipo)
        {
            return tipo switch
            {
                TiposNodoMotorAlgoritmos.SingleChoice => new NodoSingleChoiceDefinicionDto(),
                TiposNodoMotorAlgoritmos.MultiChoice => new NodoMultiChoiceDefinicionDto(),
                TiposNodoMotorAlgoritmos.NumericInput => new NodoNumericInputDefinicionDto(),
                TiposNodoMotorAlgoritmos.DateInput => new NodoDateInputDefinicionDto(),
                TiposNodoMotorAlgoritmos.Boolean => new NodoBooleanDefinicionDto(),
                TiposNodoMotorAlgoritmos.TextInput => new NodoTextInputDefinicionDto(),
                TiposNodoMotorAlgoritmos.Result => new NodoResultDefinicionDto(),
                TiposNodoMotorAlgoritmos.Info => new NodoInfoDefinicionDto(),
                TiposNodoMotorAlgoritmos.Decision => new NodoDecisionDefinicionDto(),
                TiposNodoMotorAlgoritmos.Computed => new NodoComputedDefinicionDto(),
                TiposNodoMotorAlgoritmos.Alert => new NodoAlertDefinicionDto(),
                _ => new NodoInfoDefinicionDto()
            };
        }

        private static string ConstruirClaveOpcion(string nodoClave, string valor)
        {
            return $"{nodoClave}::{valor}";
        }

        private static string HumanizarClave(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return string.Empty;

            return clave
                .Trim()
                .Replace("_", " ", StringComparison.Ordinal)
                .Replace("-", " ", StringComparison.Ordinal);
        }

        private static string Slugify(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            return texto.Trim().ToLowerInvariant().Replace(" ", "-");
        }

        private static string MapearAccionDesdeTipoTransicion(string tipoTransicion)
        {
            if (string.Equals(tipoTransicion, AccionesNodoMotorAlgoritmos.Restart, StringComparison.OrdinalIgnoreCase))
                return AccionesNodoMotorAlgoritmos.Restart;

            if (string.Equals(tipoTransicion, AccionesNodoMotorAlgoritmos.Finish, StringComparison.OrdinalIgnoreCase))
                return AccionesNodoMotorAlgoritmos.Finish;

            return AccionesNodoMotorAlgoritmos.Next;
        }

        private class AlgoritmoPersistenciaMetadataDbDto
        {
            public string Formato { get; set; } = "editor_v1";
            public string Clave { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public string? CategoriaClave { get; set; }
            public string? EvidenciaRef { get; set; }
        }

        private class VersionPersistenciaMetadataDbDto
        {
            public string Formato { get; set; } = "editor_v1";
            public string VersionClave { get; set; } = string.Empty;
            public string NodoInicioClave { get; set; } = string.Empty;
            public List<VariableInicialContextoDto> VariablesIniciales { get; set; } = new();
        }
    }
}
