namespace Ledgr.Api.Contracts;

public sealed record AuthResponseDto(
    string Token,
    DateTime ExpiresAtUtc,
    UserDto User);

