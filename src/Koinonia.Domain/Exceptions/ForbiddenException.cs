namespace Koinonia.Domain.Exceptions;

public class ForbiddenException : Exception
{
    public ForbiddenException(string mensagem) : base(mensagem) { }
}
