namespace TaskFlowAPI.Exceptions;

/// <summary>
/// Week 8 scaffolding: Throw when business validation fails.
/// Students will wire this into global exception handling middleware.
/// </summary>
public class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message)
    {
    }

    public DomainValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
