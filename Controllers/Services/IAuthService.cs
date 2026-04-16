using Peliculas.Api.DTOs;

namespace Peliculas.Api.Services
{
    public interface IAuthService
    {
        Task<(bool ok, string? error)> RegistrarAsync(RegistroDto dto);
        Task<(bool ok, string? error, AuthResponseDto? data)> LoginAsync(LoginDto dto);
    }
}