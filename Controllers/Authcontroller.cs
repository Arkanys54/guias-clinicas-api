using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        [EnableRateLimiting("AuthLoginLimiter")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginRequestDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { mensaje = "Email y contraseña son obligatorios." });

            // Buscar usuario activo por email (normalizado a minúscula)
            var usuario = await _context.Usuarios
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u =>
                    u.Email == dto.Email.Trim().ToLower() &&
                    u.Activo &&
                    u.Empresa.Activa);

            // Mensaje genérico para no revelar si el email existe o no
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
                return Unauthorized(new { mensaje = "Credenciales inválidas." });

            // Registrar último acceso
            usuario.UltimoAcceso = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Generar token JWT
            var token = GenerarToken(usuario);
            var expiracion = DateTime.UtcNow.AddHours(
                double.Parse(_config["Jwt:ExpiracionHoras"] ?? "8"));

            return Ok(new LoginResponseDTO
            {
                Token = token,
                Expiracion = expiracion,
                Usuario = new UsuarioResponseDTO
                {
                    Id = usuario.Id,
                    EmpresaId = usuario.EmpresaId,
                    NombreEmpresa = usuario.Empresa.Nombre,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Email = usuario.Email,
                    Rol = usuario.Rol,
                    Activo = usuario.Activo,
                    FechaRegistro = usuario.FechaRegistro,
                    UltimoAcceso = usuario.UltimoAcceso
                }
            });
        }

        private string GenerarToken(Models.Usuarios usuario)
        {
            var claveSecreta = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key no configurada en appsettings.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Claims que viajan dentro del token (no incluir datos sensibles)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,   usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),  // ID único del token
                new Claim("empresaId",                   usuario.EmpresaId.ToString()),
                new Claim("nombre",                      $"{usuario.Nombre} {usuario.Apellido}"),
                new Claim(ClaimTypes.Role,               usuario.Rol)
            };

            var expiracionHoras = double.Parse(_config["Jwt:ExpiracionHoras"] ?? "8");

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expiracionHoras),
                signingCredentials: credenciales
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
