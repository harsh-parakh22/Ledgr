using System.ComponentModel.DataAnnotations;

namespace Ledgr.Api.Contracts;

public sealed record LoginDto(
    [Required, EmailAddress, StringLength(150)] string Email,
    [Required, StringLength(128, MinimumLength = 6)] string Password);

