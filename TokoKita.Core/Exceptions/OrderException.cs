namespace TokoKita.Core.Exceptions;

public class OrderException : Exception
{
    public string Code { get; }

    public OrderException(
        string code,
        string message
    ) : base(message)
    {
        Code = code;
    }
}