namespace Koinonia.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string mensagem) : base(mensagem) { }
    public NotFoundException(string name, object key) : base($"{name} com id '{key}' não foi encontrado.") { }
}
