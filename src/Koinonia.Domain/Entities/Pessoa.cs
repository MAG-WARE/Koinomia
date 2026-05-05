namespace Koinonia.Domain.Entities;

public class Pessoa
{
    public int PessoaID { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Grupo> GruposCriados { get; set; } = new List<Grupo>();
    public ICollection<GrupoPessoa> GruposPessoa { get; set; } = new List<GrupoPessoa>();
    public ICollection<Convite> ConvitesEnviados { get; set; } = new List<Convite>();
    public ICollection<GrupoToken> TokensCriados { get; set; } = new List<GrupoToken>();
    public ICollection<Notificacao> Notificacoes { get; set; } = new List<Notificacao>();
}
