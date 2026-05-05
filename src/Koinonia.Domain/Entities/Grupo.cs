namespace Koinonia.Domain.Entities;

public class Grupo
{
    public Guid GrupoID { get; set; }
    public int CriadorID { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Publico { get; set; } = false;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public Pessoa Criador { get; set; } = null!;
    public ICollection<GrupoPessoa> Membros { get; set; } = new List<GrupoPessoa>();
    public ICollection<Convite> Convites { get; set; } = new List<Convite>();
    public ICollection<GrupoToken> Tokens { get; set; } = new List<GrupoToken>();
}
