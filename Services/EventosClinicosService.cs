using System.Text.Json;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.DTOs.EventosClinicos;
using GuiasClinicasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Services
{
    public interface IEventosClinicosService
    {
        Task<EventoClinicoDetalleDto> SimularEventoAsync(SimularEventoClinicoRequestDto request, Usuarios usuarioActual, bool esAdmin);
        EventoClinicoResumenDto ConstruirResumenEvento(EventosClinicos evento);
        AlertaClinicaResumenDto ConstruirResumenAlerta(AlertasClinicas alerta);
        Task<EventoClinicoDetalleDto> ConstruirDetalleEventoAsync(EventosClinicos evento);
        Task<AlertaClinicaDetalleDto> ConstruirDetalleAlertaAsync(AlertasClinicas alerta);
    }

    public class EventosClinicosService : IEventosClinicosService
    {
        private readonly AppDbContext _context;
        private readonly IBuscadorService _buscadorService;
        private readonly IPushNotificationService _pushNotificationService;

        public EventosClinicosService(
            AppDbContext context,
            IBuscadorService buscadorService,
            IPushNotificationService pushNotificationService)
        {
            _context = context;
            _buscadorService = buscadorService;
            _pushNotificationService = pushNotificationService;
        }

        public async Task<EventoClinicoDetalleDto> SimularEventoAsync(
            SimularEventoClinicoRequestDto request,
            Usuarios usuarioActual,
            bool esAdmin)
        {
            if (string.IsNullOrWhiteSpace(request.TipoEvento))
                throw new InvalidOperationException("El tipo de evento es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.ValorPrincipal))
                throw new InvalidOperationException("El valor principal del evento es obligatorio.");

            var paciente = await _context.Pacientes
                .Include(p => p.MedicoResponsable)
                .FirstOrDefaultAsync(p => p.Id == request.PacienteId && p.Activo);

            if (paciente == null)
                throw new InvalidOperationException("El paciente indicado no existe o está inactivo.");

            if (!esAdmin && paciente.EmpresaId != usuarioActual.EmpresaId)
                throw new InvalidOperationException("No puedes crear eventos para pacientes de otra empresa.");

            var medicoId = request.MedicoId.GetValueOrDefault() > 0
                ? request.MedicoId!.Value
                : paciente.MedicoResponsableId;

            var medico = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == medicoId && u.Activo);

            if (medico == null)
                throw new InvalidOperationException("El médico encargado no existe o está inactivo.");

            if (!esAdmin && medico.EmpresaId != usuarioActual.EmpresaId)
                throw new InvalidOperationException("No puedes asignar eventos a médicos de otra empresa.");

            var terminoInterpretado = ResolverTerminoBusqueda(request);
            var resultadoBusqueda = await _buscadorService.BuscarHallazgoYRecomendacionesAsync(terminoInterpretado)
                                   ?? await _buscadorService.BuscarHallazgoYRecomendacionesAsync(request.ValorPrincipal);

            var algoritmoSugerido = await BuscarAlgoritmoSugeridoAsync(terminoInterpretado, resultadoBusqueda);

            var evento = new EventosClinicos
            {
                PacienteId = paciente.Id,
                MedicoId = medico.Id,
                CreadoPorId = usuarioActual.Id,
                TipoEvento = request.TipoEvento.Trim(),
                Subtipo = request.Subtipo?.Trim(),
                ValorPrincipal = request.ValorPrincipal.Trim(),
                Unidad = request.Unidad?.Trim(),
                Origen = "simulado",
                Estado = "procesado",
                EsCritico = request.EsCritico,
                FechaEvento = request.FechaEvento ?? DateTime.UtcNow,
                FechaCreacion = DateTime.UtcNow,
                Procesado = true,
                PayloadJson = request.PayloadJson,
                Observaciones = request.Observaciones
            };

            _context.EventosClinicos.Add(evento);
            await _context.SaveChangesAsync();

            var snapshot = CrearSnapshot(terminoInterpretado, resultadoBusqueda, algoritmoSugerido);
            var alerta = new AlertasClinicas
            {
                EventoClinicoId = evento.Id,
                PacienteId = paciente.Id,
                MedicoId = medico.Id,
                TipoAlerta = request.EsCritico ? "resultado_critico" : "resultado_clinico",
                Titulo = request.EsCritico ? "Resultado crítico recibido" : "Nuevo resultado clínico",
                Mensaje = ConstruirMensajeAlerta(paciente, request, resultadoBusqueda),
                Nivel = request.EsCritico ? "alta" : "media",
                Leida = false,
                Resuelta = false,
                FechaCreacion = DateTime.UtcNow,
                ResumenRecomendaciones = ConstruirResumenRecomendaciones(resultadoBusqueda),
                HallazgoClave = resultadoBusqueda?.HallazgoNombre ?? terminoInterpretado,
                AlgoritmoSugeridoId = algoritmoSugerido?.Id,
                DatosAccionJson = JsonSerializer.Serialize(snapshot)
            };

            _context.AlertasClinicas.Add(alerta);
            await _context.SaveChangesAsync();

            alerta.Paciente = paciente;
            alerta.Medico = medico;
            alerta.AlgoritmoSugerido = algoritmoSugerido;

            await _pushNotificationService.NotificarNuevaAlertaClinicaAsync(alerta);

            var eventoCompleto = await _context.EventosClinicos
                .AsNoTracking()
                .Include(e => e.Paciente)
                .Include(e => e.Medico)
                .Include(e => e.AlertasClinicas)
                    .ThenInclude(a => a.AlgoritmoSugerido)
                .FirstAsync(e => e.Id == evento.Id);

            return await ConstruirDetalleEventoAsync(eventoCompleto);
        }

        public EventoClinicoResumenDto ConstruirResumenEvento(EventosClinicos evento)
        {
            var primeraAlerta = evento.AlertasClinicas
                ?.OrderByDescending(a => a.FechaCreacion)
                .FirstOrDefault();

            var snapshot = LeerSnapshot(primeraAlerta?.DatosAccionJson);

            return new EventoClinicoResumenDto
            {
                Id = evento.Id,
                PacienteId = evento.PacienteId,
                PacienteNombre = $"{evento.Paciente?.Nombre} {evento.Paciente?.Apellido}".Trim(),
                MedicoId = evento.MedicoId,
                MedicoNombre = $"{evento.Medico?.Nombre} {evento.Medico?.Apellido}".Trim(),
                TipoEvento = evento.TipoEvento,
                Subtipo = evento.Subtipo,
                ValorPrincipal = evento.ValorPrincipal,
                Unidad = evento.Unidad,
                Origen = evento.Origen,
                Estado = evento.Estado,
                EsCritico = evento.EsCritico,
                Procesado = evento.Procesado,
                FechaEvento = evento.FechaEvento,
                FechaCreacion = evento.FechaCreacion,
                AlertasGeneradas = evento.AlertasClinicas?.Count ?? 0,
                HallazgoClave = primeraAlerta?.HallazgoClave,
                TerminoInterpretado = snapshot?.TerminoBusqueda
            };
        }

        public Task<EventoClinicoDetalleDto> ConstruirDetalleEventoAsync(EventosClinicos evento)
        {
            var resumen = ConstruirResumenEvento(evento);
            var recomendaciones = new List<RecomendacionDetalleDto>();
            var alertas = new List<AlertaClinicaResumenDto>();

            foreach (var alerta in evento.AlertasClinicas.OrderByDescending(a => a.FechaCreacion))
            {
                alertas.Add(ConstruirResumenAlerta(alerta));
                var snapshot = LeerSnapshot(alerta.DatosAccionJson);
                if (snapshot?.Recomendaciones?.Any() == true && recomendaciones.Count == 0)
                    recomendaciones = snapshot.Recomendaciones;
            }

            return Task.FromResult(new EventoClinicoDetalleDto
            {
                Id = resumen.Id,
                PacienteId = resumen.PacienteId,
                PacienteNombre = resumen.PacienteNombre,
                MedicoId = resumen.MedicoId,
                MedicoNombre = resumen.MedicoNombre,
                TipoEvento = resumen.TipoEvento,
                Subtipo = resumen.Subtipo,
                ValorPrincipal = resumen.ValorPrincipal,
                Unidad = resumen.Unidad,
                Origen = resumen.Origen,
                Estado = resumen.Estado,
                EsCritico = resumen.EsCritico,
                Procesado = resumen.Procesado,
                FechaEvento = resumen.FechaEvento,
                FechaCreacion = resumen.FechaCreacion,
                AlertasGeneradas = resumen.AlertasGeneradas,
                HallazgoClave = resumen.HallazgoClave,
                TerminoInterpretado = resumen.TerminoInterpretado,
                Observaciones = evento.Observaciones,
                PayloadJson = evento.PayloadJson,
                Alertas = alertas,
                Recomendaciones = recomendaciones
            });
        }

        public AlertaClinicaResumenDto ConstruirResumenAlerta(AlertasClinicas alerta)
        {
            return new AlertaClinicaResumenDto
            {
                Id = alerta.Id,
                EventoClinicoId = alerta.EventoClinicoId,
                PacienteId = alerta.PacienteId,
                PacienteNombre = $"{alerta.Paciente?.Nombre} {alerta.Paciente?.Apellido}".Trim(),
                MedicoId = alerta.MedicoId,
                MedicoNombre = $"{alerta.Medico?.Nombre} {alerta.Medico?.Apellido}".Trim(),
                TipoAlerta = alerta.TipoAlerta,
                Titulo = alerta.Titulo,
                Mensaje = alerta.Mensaje,
                Nivel = alerta.Nivel,
                Leida = alerta.Leida,
                Resuelta = alerta.Resuelta,
                FechaCreacion = alerta.FechaCreacion,
                FechaLectura = alerta.FechaLectura,
                FechaResolucion = alerta.FechaResolucion,
                ResumenRecomendaciones = alerta.ResumenRecomendaciones,
                HallazgoClave = alerta.HallazgoClave,
                AlgoritmoSugeridoId = alerta.AlgoritmoSugeridoId,
                AlgoritmoSugeridoNombre = alerta.AlgoritmoSugerido?.Nombre
            };
        }

        public async Task<AlertaClinicaDetalleDto> ConstruirDetalleAlertaAsync(AlertasClinicas alerta)
        {
            var resumen = ConstruirResumenAlerta(alerta);
            var snapshot = LeerSnapshot(alerta.DatosAccionJson);

            EventoClinicoResumenDto? eventoResumen = null;
            if (alerta.EventoClinico != null)
                eventoResumen = ConstruirResumenEvento(alerta.EventoClinico);

            var recomendaciones = snapshot?.Recomendaciones ?? new List<RecomendacionDetalleDto>();

            if (!recomendaciones.Any() && !string.IsNullOrWhiteSpace(alerta.HallazgoClave))
            {
                var busqueda = await _buscadorService.BuscarHallazgoYRecomendacionesAsync(alerta.HallazgoClave);
                recomendaciones = busqueda?.Recomendaciones ?? new List<RecomendacionDetalleDto>();
            }

            return new AlertaClinicaDetalleDto
            {
                Id = resumen.Id,
                EventoClinicoId = resumen.EventoClinicoId,
                PacienteId = resumen.PacienteId,
                PacienteNombre = resumen.PacienteNombre,
                MedicoId = resumen.MedicoId,
                MedicoNombre = resumen.MedicoNombre,
                TipoAlerta = resumen.TipoAlerta,
                Titulo = resumen.Titulo,
                Mensaje = resumen.Mensaje,
                Nivel = resumen.Nivel,
                Leida = resumen.Leida,
                Resuelta = resumen.Resuelta,
                FechaCreacion = resumen.FechaCreacion,
                FechaLectura = resumen.FechaLectura,
                FechaResolucion = resumen.FechaResolucion,
                ResumenRecomendaciones = resumen.ResumenRecomendaciones,
                HallazgoClave = resumen.HallazgoClave,
                AlgoritmoSugeridoId = resumen.AlgoritmoSugeridoId,
                AlgoritmoSugeridoNombre = resumen.AlgoritmoSugeridoNombre,
                EventoClinico = eventoResumen,
                Recomendaciones = recomendaciones,
                DatosAccionJson = alerta.DatosAccionJson,
                TerminoInterpretado = snapshot?.TerminoBusqueda
            };
        }

        private async Task<Algoritmos?> BuscarAlgoritmoSugeridoAsync(string termino, BusquedaResultadoDto? resultadoBusqueda)
        {
            var terminoNormalizado = $"{termino} {resultadoBusqueda?.HallazgoNombre}".Trim().ToLowerInvariant();

            var algoritmos = await _context.Algoritmos
                .AsNoTracking()
                .Where(a => a.Activo)
                .ToListAsync();

            return algoritmos
                .Select(a => new
                {
                    Algoritmo = a,
                    Puntaje =
                        CalcularCoincidencia(a.Nombre, terminoNormalizado) * 3 +
                        CalcularCoincidencia(a.Descripcion, terminoNormalizado) * 2 +
                        CalcularCoincidencia(a.EvidenciaRef, terminoNormalizado)
                })
                .Where(x => x.Puntaje > 0)
                .OrderByDescending(x => x.Puntaje)
                .Select(x => x.Algoritmo)
                .FirstOrDefault();
        }

        private static int CalcularCoincidencia(string? texto, string termino)
        {
            if (string.IsNullOrWhiteSpace(texto) || string.IsNullOrWhiteSpace(termino))
                return 0;

            var textoNormalizado = texto.ToLowerInvariant();
            var puntaje = 0;

            foreach (var palabra in termino.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct())
            {
                if (palabra.Length < 3)
                    continue;

                if (textoNormalizado.Contains(palabra))
                    puntaje += 10;
            }

            return puntaje;
        }

        private static string ResolverTerminoBusqueda(SimularEventoClinicoRequestDto request)
        {
            var texto = $"{request.TipoEvento} {request.Subtipo} {request.ValorPrincipal}".ToLowerInvariant();

            if (texto.Contains("candida auris"))
                return "candida auris";

            if (texto.Contains("hemocultivo") && texto.Contains("candida"))
                return "candidemia";

            if (texto.Contains("vulvo") && texto.Contains("candida"))
                return "candidiasis vulvovaginal";

            if (texto.Contains("cvv"))
                return "candidiasis vulvovaginal";

            if (texto.Contains("resistencia") && texto.Contains("fluconazol"))
                return "resistencia fluconazol";

            return request.ValorPrincipal.Trim();
        }

        private static string ConstruirMensajeAlerta(
            Pacientes paciente,
            SimularEventoClinicoRequestDto request,
            BusquedaResultadoDto? resultadoBusqueda)
        {
            var nombre = $"{paciente.Nombre} {paciente.Apellido}".Trim();
            var baseMensaje = $"Paciente: {nombre}. Resultado: {request.TipoEvento} - {request.ValorPrincipal}.";

            if (resultadoBusqueda == null)
                return baseMensaje;

            return $"{baseMensaje} Posible hallazgo relacionado: {resultadoBusqueda.HallazgoNombre}.";
        }

        private static string? ConstruirResumenRecomendaciones(BusquedaResultadoDto? resultadoBusqueda)
        {
            if (resultadoBusqueda?.Recomendaciones == null || !resultadoBusqueda.Recomendaciones.Any())
                return null;

            return string.Join(" | ",
                resultadoBusqueda.Recomendaciones
                    .OrderByDescending(r => r.Prioridad)
                    .Take(3)
                    .Select(r => r.Titulo));
        }

        private static AlertaClinicaSnapshot CrearSnapshot(
            string terminoInterpretado,
            BusquedaResultadoDto? resultadoBusqueda,
            Algoritmos? algoritmoSugerido)
        {
            return new AlertaClinicaSnapshot
            {
                TerminoBusqueda = terminoInterpretado,
                HallazgoNombre = resultadoBusqueda?.HallazgoNombre,
                HallazgoDescripcion = resultadoBusqueda?.HallazgoDescripcion,
                AlgoritmoSugeridoId = algoritmoSugerido?.Id,
                AlgoritmoSugeridoNombre = algoritmoSugerido?.Nombre,
                Recomendaciones = resultadoBusqueda?.Recomendaciones ?? new List<RecomendacionDetalleDto>()
            };
        }

        private static AlertaClinicaSnapshot? LeerSnapshot(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<AlertaClinicaSnapshot>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return null;
            }
        }

        private class AlertaClinicaSnapshot
        {
            public string? TerminoBusqueda { get; set; }
            public string? HallazgoNombre { get; set; }
            public string? HallazgoDescripcion { get; set; }
            public int? AlgoritmoSugeridoId { get; set; }
            public string? AlgoritmoSugeridoNombre { get; set; }
            public List<RecomendacionDetalleDto> Recomendaciones { get; set; } = new();
        }
    }
}
