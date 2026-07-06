using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/Usuarios/me
        // Cualquier usuario autenticado puede ver sus propios datos
        [HttpGet("me")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<UsuarioResponseDTO>> GetMiPerfil()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                        ?? User.FindFirst("sub");

            if (claim == null || !int.TryParse(claim.Value, out int usuarioId))
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var u = await _context.Usuarios
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);

            if (u == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(new UsuarioResponseDTO
            {
                Id = u.Id,
                EmpresaId = u.EmpresaId,
                NombreEmpresa = u.Empresa.Nombre,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email,
                Rol = u.Rol,
                Activo = u.Activo,
                FechaRegistro = u.FechaRegistro,
                UltimoAcceso = u.UltimoAcceso
            });
        }
        // GET: api/Usuarios
        // Solo Admin puede listar todos los usuarios
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDTO>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Empresa)
                .Select(u => new UsuarioResponseDTO
                {
                    Id = u.Id,
                    EmpresaId = u.EmpresaId,
                    NombreEmpresa = u.Empresa.Nombre,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Email = u.Email,
                    Rol = u.Rol,
                    Activo = u.Activo,
                    FechaRegistro = u.FechaRegistro,
                    UltimoAcceso = u.UltimoAcceso
                })
                .ToListAsync();

            return Ok(usuarios);
        }



        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<UsuarioResponseDTO>> GetUsuario(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var u = await _context.Usuarios
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (u == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            if (User.IsInRole("Empresa") && usuarioActual.EmpresaId != u.EmpresaId)
                return Forbid();

            return Ok(new UsuarioResponseDTO
            {
                Id = u.Id,
                EmpresaId = u.EmpresaId,
                NombreEmpresa = u.Empresa.Nombre,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email,
                Rol = u.Rol,
                Activo = u.Activo,
                FechaRegistro = u.FechaRegistro,
                UltimoAcceso = u.UltimoAcceso
            });
        }

        // POST: api/Usuarios
        // Crea un nuevo usuario hasheando la contraseña con BCrypt
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UsuarioResponseDTO>> PostUsuario(UsuarioCreateDTO dto)
        {
            // Validar que la empresa exista y esté activa
            bool empresaActiva = await _context.Empresas
                .AnyAsync(e => e.Id == dto.EmpresaId && e.Activa);

            if (!empresaActiva)
                return BadRequest(new { mensaje = "La empresa indicada no existe o está inactiva." });

            // Validar email duplicado
            bool emailExiste = await _context.Usuarios
                .AnyAsync(u => u.Email == dto.Email.Trim().ToLower());

            if (emailExiste)
                return Conflict(new { mensaje = "Ya existe un usuario con ese email." });

            // Validar complejidad de contraseña
            if (!PasswordEsSegura(dto.Password))
                return BadRequest(new { mensaje = "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula, un número y un carácter especial." });

            var usuario = new Usuarios
            {
                EmpresaId = dto.EmpresaId,
                Nombre = dto.Nombre.Trim(),
                Apellido = dto.Apellido.Trim(),
                Email = dto.Email.Trim().ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),  // Hash seguro
                Rol = dto.Rol.Trim(),
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // Cargar la empresa para el DTO de respuesta
            await _context.Entry(usuario).Reference(u => u.Empresa).LoadAsync();

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, new UsuarioResponseDTO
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
            });
        }

        // PUT: api/Usuarios/5
        // Actualiza datos del usuario, sin tocar la contraseña
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioUpdateDTO dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            // Validar que la empresa destino exista y esté activa
            bool empresaActiva = await _context.Empresas
                .AnyAsync(e => e.Id == dto.EmpresaId && e.Activa);

            if (!empresaActiva)
                return BadRequest(new { mensaje = "La empresa indicada no existe o está inactiva." });

            // Validar email duplicado en otro usuario
            bool emailDuplicado = await _context.Usuarios
                .AnyAsync(u => u.Email == dto.Email.Trim().ToLower() && u.Id != id);

            if (emailDuplicado)
                return Conflict(new { mensaje = "El email ya está en uso por otro usuario." });

            usuario.EmpresaId = dto.EmpresaId;
            usuario.Nombre = dto.Nombre.Trim();
            usuario.Apellido = dto.Apellido.Trim();
            usuario.Email = dto.Email.Trim().ToLower();
            usuario.Rol = dto.Rol.Trim();
            usuario.Activo = dto.Activo;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExiste(id))
                    return NotFound(new { mensaje = "Usuario no encontrado." });
                throw;
            }

            return NoContent();
        }

        // PUT: api/Usuarios/5/cambiar-password
        // Endpoint exclusivo para cambiar la contraseña del usuario autenticado
        [HttpPut("{id}/cambiar-password")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> CambiarPassword(int id, CambiarPasswordDTO dto)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            if (usuarioActual.Id != id)
                return Forbid();

            // Verificar contraseña actual
            if (!BCrypt.Net.BCrypt.Verify(dto.PasswordActual, usuarioActual.PasswordHash))
                return BadRequest(new { mensaje = "La contraseña actual es incorrecta." });

            // Validar que las nuevas contraseñas coincidan
            if (dto.PasswordNueva != dto.ConfirmarPassword)
                return BadRequest(new { mensaje = "La nueva contraseña y su confirmación no coinciden." });

            // Validar complejidad
            if (!PasswordEsSegura(dto.PasswordNueva))
                return BadRequest(new { mensaje = "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula, un número y un carácter especial." });

            usuarioActual.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordNueva);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Usuarios/5/resetear-password
        // Admin o Empresa restablecen la contraseña de un usuario sin necesitar la contraseña actual.
        // Admin puede resetear cualquier usuario.
        // Empresa solo puede resetear usuarios de su propia empresa.
        [HttpPut("{id}/resetear-password")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<IActionResult> ResetearPassword(int id, ResetearPasswordDTO dto)
        {
            // Resolver el id del solicitante desde el token
            var claimId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;
            if (!int.TryParse(claimId, out int solicitanteId))
                return Unauthorized(new { mensaje = "Token inválido." });

            var usuario = await _context.Usuarios
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            // Si el rol es Empresa, solo puede resetear usuarios de su misma empresa
            if (User.IsInRole("Empresa"))
            {
                var solicitante = await _context.Usuarios.FindAsync(solicitanteId);
                if (solicitante == null || solicitante.EmpresaId != usuario.EmpresaId)
                    return Forbid();
            }

            // Validar que las contraseñas coincidan
            if (dto.PasswordNueva != dto.ConfirmarPassword)
                return BadRequest(new { mensaje = "La nueva contraseña y su confirmación no coinciden." });

            // Validar complejidad
            if (!PasswordEsSegura(dto.PasswordNueva))
                return BadRequest(new { mensaje = "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula, un número y un carácter especial." });

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordNueva);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = $"Contraseña del usuario {usuario.Nombre} {usuario.Apellido} restablecida correctamente."
            });
        }

        // DELETE: api/Usuarios/5  (borrado lógico)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            // Borrado lógico: desactiva el usuario en lugar de eliminarlo
            usuario.Activo = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ── Helpers ─────────────────────────────────────────────────────────────

        private bool UsuarioExiste(int id) =>
            _context.Usuarios.Any(u => u.Id == id);

        private async Task<Usuarios?> ObtenerUsuarioActualAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return await _context.Usuarios
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);
        }

        // Valida: mínimo 8 chars, 1 mayúscula, 1 minúscula, 1 número, 1 especial
        private static bool PasswordEsSegura(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return false;
            bool tieneMayuscula = password.Any(char.IsUpper);
            bool tieneMinuscula = password.Any(char.IsLower);
            bool tieneNumero = password.Any(char.IsDigit);
            bool tieneEspecial = password.Any(c => !char.IsLetterOrDigit(c));
            return tieneMayuscula && tieneMinuscula && tieneNumero && tieneEspecial;
        }
    }
}
