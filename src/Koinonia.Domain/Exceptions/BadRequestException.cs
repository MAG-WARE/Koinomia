namespace Koinonia.Domain.Exceptions;

public class BadRequestException : Exception
{
    public BadRequestException(string mensagem) : base(mensagem) { }
}
