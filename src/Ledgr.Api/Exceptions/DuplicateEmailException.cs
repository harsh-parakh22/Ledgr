namespace Ledgr.Api.Exceptions;

public sealed class DuplicateEmailException : LedgrException
{
    public DuplicateEmailException(string email)
        : base($"An account with email {email} already exists.", 409, "Duplicate email")
    {
    }
}

