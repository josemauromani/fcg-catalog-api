namespace FCG.Catalog.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public static void When(bool invalidCondition, string message)
    {
        if (invalidCondition)
        {
            throw new DomainException(message);
        }
    }
}
