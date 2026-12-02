namespace Ledgr.Api.Exceptions;

public sealed class InvalidCredentialsException : LedgrException
{
    public InvalidCredentialsException()
        : base("The email or password provided is incorrect.", 401, "Invalid credentials")
    {
    }
}

