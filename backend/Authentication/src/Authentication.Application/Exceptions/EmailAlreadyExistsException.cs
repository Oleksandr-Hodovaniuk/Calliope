namespace Authentication.Application.Exceptions;

public sealed class EmailAlreadyExistsException : Exception
{
    public string Email { get; }

    public EmailAlreadyExistsException(string email)
        : base($"A user with email '{email}' already in use.")
    {
        Email = email;
    }
}
