namespace DomainLayer.Exceptions;

/// <summary>
/// Raised when a domain invariant is violated (invalid price, negative stock, ...).
/// The API layer translates this exception into an HTTP 400 response.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
