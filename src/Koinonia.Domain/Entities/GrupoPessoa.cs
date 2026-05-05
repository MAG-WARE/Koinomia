namespace Koinonia.Domain.Entities;

public class GrupoPessoa
{
    public int PessoaID { get; set; }
    public Guid GrupoID { get; set; }
    public bool Administrador { get; set; } = false;
    public DateTime DataEntrada { get; set; } = DateTime.UtcNow;

    public Pessoa Pessoa { get; set; } = null!;
    public Grupo Grupo { get; set; } = null!;
}
