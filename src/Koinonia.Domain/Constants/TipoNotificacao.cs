namespace Koinonia.Domain.Constants;

public static class TipoNotificacao
{
    // Convites
    public const string ConviteRecebido = "CONVITE_RECEBIDO";
    public const string ConviteAceito   = "CONVITE_ACEITO";
    public const string ConviteRecusado = "CONVITE_RECUSADO";

    // Grupos
    public const string MembroEntrou    = "MEMBRO_ENTROU";
    public const string MembroSaiu      = "MEMBRO_SAIU";
    public const string MembroRemovido  = "MEMBRO_REMOVIDO";
    public const string GrupoAtualizado = "GRUPO_ATUALIZADO";

    // Reservados para módulos futuros (não implementados)
    // Pedidos de Oração
    // public const string PedidoCriado       = "PEDIDO_CRIADO";
    // public const string AlguemOrou         = "ALGUEM_OROU";
    // public const string PedidoRespondido   = "PEDIDO_RESPONDIDO";
    // public const string LembreteOracao     = "LEMBRETE_ORACAO";

    // Bíblia
    // public const string AnotacaoCompartilhada = "ANOTACAO_COMPARTILHADA";
    // public const string ComentarioAnotacao    = "COMENTARIO_ANOTACAO";
}
