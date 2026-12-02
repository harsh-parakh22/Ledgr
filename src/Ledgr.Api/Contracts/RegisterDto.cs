using System.ComponentModel.DataAnnotations;

namespace Ledgr.Api.Contracts;

public sealed record RegisterDto(
    [Required, EmailAddress, StringLength(150)] string Email,
    [Required, StringLength(120, MinimumLength = 2)] string FullName,
    [Required, StringLength(128, MinimumLength = 8)] string Password);

