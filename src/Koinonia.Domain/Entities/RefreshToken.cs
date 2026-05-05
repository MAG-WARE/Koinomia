namespace Koinonia.Domain.Entities;

public class RefreshToken
{
    public int RefreshTokenID { get; set; }
    public int PessoaID { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime DataExpiracao { get; set; }
    public bool Revogado { get; set; } = false;

    public Pessoa Pessoa { get; set; } = null!;
}
