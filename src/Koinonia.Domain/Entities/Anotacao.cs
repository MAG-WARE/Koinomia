namespace Koinonia.Domain.Entities;

public class Anotacao
{
    public Guid AnotacaoID { get; set; }
    public int AutorID { get; set; }
    public Guid? GrupoID { get; set; }
    public int LivroId { get; set; }
    public int Capitulo { get; set; }
    public int Versiculo { get; set; }
    public string Texto { get; set; } = string.Empty;
    public string VersiculoTexto { get; set; } = string.Empty;
    public bool Publica { get; set; } = false;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public Pessoa Autor { get; set; } = null!;
    public Grupo? Grupo { get; set; }
    public ICollection<AnotacaoReacao> Reacoes { get; set; } = new List<AnotacaoReacao>();
}
