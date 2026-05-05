namespace Koinonia.Domain.Entities;

public class GrupoToken
{
    public int GrupoTokenID { get; set; }
    public Guid GrupoID { get; set; }
    public int CriadoPorID { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime DataExpiracao { get; set; }
    public bool Ativo { get; set; } = true;
    public int Usos { get; set; } = 0;
    public int? LimiteUsos { get; set; }

    public Grupo Grupo { get; set; } = null!;
    public Pessoa CriadoPor { get; set; } = null!;
}
