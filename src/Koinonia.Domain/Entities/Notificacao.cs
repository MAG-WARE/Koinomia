namespace Koinonia.Domain.Entities;

public class Notificacao
{
    public int NotificacaoID { get; set; }
    public int UsuarioID { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Mensagem { get; set; }
    public string? ReferenciaID { get; set; }
    public string? ReferenciaTipo { get; set; }
    public bool Lida { get; set; } = false;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public Pessoa Usuario { get; set; } = null!;
}
