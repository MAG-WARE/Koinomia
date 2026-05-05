using Koinonia.Domain.Enums;

namespace Koinonia.Domain.Entities;

public class Convite
{
    public int ConviteID { get; set; }
    public Guid GrupoID { get; set; }
    public int ConvidadoPorID { get; set; }
    public string ConvidadoEmail { get; set; } = string.Empty;
    public StatusConvite Status { get; set; } = StatusConvite.Pendente;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataResposta { get; set; }

    public Grupo Grupo { get; set; } = null!;
    public Pessoa ConvidadoPor { get; set; } = null!;
}
