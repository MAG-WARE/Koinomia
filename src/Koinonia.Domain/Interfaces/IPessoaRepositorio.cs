using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IPessoaRepositorio : IRepositorioBase<Pessoa>
{
    Task<Pessoa?> ObterPorEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email);
}
