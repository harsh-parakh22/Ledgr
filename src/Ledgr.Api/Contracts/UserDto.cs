using Ledgr.Api.Domain;

namespace Ledgr.Api.Contracts;

public sealed record UserDto(
    int Id,
    string Email,
    string FullName,
    string Role,
    DateTime CreatedAtUtc)
{
    public static UserDto From(User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Role.ToString(),
        user.CreatedAtUtc);
}

