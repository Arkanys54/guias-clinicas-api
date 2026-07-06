namespace GuiasClinicasAPI.DTOs.EventosClinicos
{
    public class PacienteCreateUpdateDto
    {
        public int EmpresaId { get; set; }
        public int MedicoResponsableId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Documento { get; set; }
        public string? HistoriaClinica { get; set; }
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class PacienteResumenDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string NombreCompleto { get; set; }
        public string Documento { get; set; }
        public string? HistoriaClinica { get; set; }
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? Edad { get; set; }
        public bool Activo { get; set; }
        public int MedicoResponsableId { get; set; }
        public string MedicoResponsableNombre { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class MedicoReferenciaDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
    }

    public class CatalogoSimulacionClinicaDto
    {
        public List<PacienteResumenDto> Pacientes { get; set; } = new();
        public List<MedicoReferenciaDto> Medicos { get; set; } = new();
    }
}

