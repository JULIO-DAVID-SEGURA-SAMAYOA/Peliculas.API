using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Peliculas.Api.Data;
using Peliculas.Api.DTOs;
using Peliculas.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Peliculas.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<(bool ok, string? error)> RegistrarAsync(RegistroDto dto)
        {
            var usuarioLogin = dto.UsuarioLogin.Trim();

            if (string.IsNullOrWhiteSpace(usuarioLogin))
                return (false, "El usuario es obligatorio.");

            var existe = await _db.Usuarios.AnyAsync(u => u.UsuarioLogin == usuarioLogin);
            if (existe) return (false, "El usuario ya existe");

            var nuevo = new Usuario
            {
                NombreCompleto = dto.NombreCompleto.Trim(),
                UsuarioLogin = usuarioLogin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Rol = "Usuario"
            };

            _db.Usuarios.Add(nuevo);
            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool ok, string? error, AuthResponseDto? data)> LoginAsync(LoginDto dto)
        {
            var usuarioLogin = dto.UsuarioLogin.Trim();
            var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.UsuarioLogin == usuarioLogin);

            if (user is null) return (false, "Usuario o contraseña incorrectos.", null);

            var okPass = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!okPass) return (false, "Usuario o contraseñas incorrectos.", null);

            var token = GenerarToken(user, out DateTime expira);

            return (true, null, new AuthResponseDto
            {
                Token = token,
                Expira = expira,
                UsuarioLogin = user.UsuarioLogin,
                Rol = user.Rol,
            });
        }

        private string GenerarToken(Usuario user, out DateTime expira)
        {
            var key = _config["Jwt:Key"]!;
            var issuer = _config["Jwt:Issuer"]!;
            var audience = _config["Jwt:Audience"]!;
            var minutes = int.Parse(_config["Jwt:ExpireMinutes"]!);

            expira = DateTime.UtcNow.AddMinutes(minutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UsuarioLogin),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expira,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}