namespace GuiasClinicasAPI.DTOs
{
    // DTO de respuesta: nunca expone PasswordHash
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string NombreEmpresa { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? UltimoAcceso { get; set; }
    }

    // DTO para crear usuario
    public class UsuarioCreateDTO
    {
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }   // Contraseña en texto plano, se hashea en el controlador
        public string Rol { get; set; }
    }

    // DTO para actualizar usuario (sin cambiar contraseña)
    public class UsuarioUpdateDTO
    {
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
    }

    // DTO para cambiar contraseña (el usuario conoce la actual)
    public class CambiarPasswordDTO
    {
        public string PasswordActual { get; set; }
        public string PasswordNueva { get; set; }
        public string ConfirmarPassword { get; set; }
    }

    // DTO para que Admin/Empresa restablezca la contraseña de un usuario sin necesitar la actual
    public class ResetearPasswordDTO
    {
        public string PasswordNueva { get; set; }
        public string ConfirmarPassword { get; set; }
    }
}