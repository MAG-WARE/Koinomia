namespace Koinonia.Domain.Exceptions;

public class ConflictException : Exception
{
    public ConflictException(string mensagem) : base(mensagem) { }
}
