using Ledgr.Api.Contracts;

namespace Ledgr.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);

    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);

    Task<UserDto?> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
}

