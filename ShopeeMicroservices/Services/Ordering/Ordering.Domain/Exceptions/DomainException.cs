namespace Ordering.Domain.Exceptions;

// A business rule of the domain model was broken.
public class DomainException(string message) : Exception(message)
{
}
