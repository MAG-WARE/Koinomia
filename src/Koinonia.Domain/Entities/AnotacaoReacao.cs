using Koinonia.Domain.Enums;

namespace Koinonia.Domain.Entities;

public class AnotacaoReacao
{
    public int AnotacaoReacaoID { get; set; }
    public Guid AnotacaoID { get; set; }
    public int PessoaID { get; set; }
    public TipoReacao Tipo { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public Anotacao Anotacao { get; set; } = null!;
    public Pessoa Pessoa { get; set; } = null!;
}
