namespace GuiasClinicasAPI.DTOs
{
    // DTO de respuesta de empresa (incluye conteo de usuarios)
    public class EmpresaResponseDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? NIT { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int TotalUsuarios { get; set; }
    }

    // DTO para crear o actualizar empresa
    public class EmpresaCreateUpdateDTO
    {
        public string Nombre { get; set; }
        public string? NIT { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public bool Activa { get; set; } = true;
    }

    // DTO para inicio de sesión
    public class LoginRequestDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    // DTO de respuesta tras login exitoso
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public DateTime Expiracion { get; set; }
        public UsuarioResponseDTO Usuario { get; set; }
    }
}