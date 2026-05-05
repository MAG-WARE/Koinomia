using FluentValidation;
using Koinonia.Application.DTOs.Convite;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Constants;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class ConviteService : IConviteService
{
    private readonly IUnitOfWork _uow;
    private readonly IValidator<CriarConviteRequest> _criarValidator;
    private readonly INotificationDispatcher _dispatcher;

    public ConviteService(
        IUnitOfWork uow,
        IValidator<CriarConviteRequest> criarValidator,
        INotificationDispatcher dispatcher)
    {
        _uow = uow;
        _criarValidator = criarValidator;
        _dispatcher = dispatcher;
    }

    public async Task<ConviteResponse> ConvidarAsync(int adminId, Guid grupoId, CriarConviteRequest request)
    {
        var resultado = await _criarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem convidar membros.");

        var admin = await _uow.Pessoas.ObterPorIdAsync(adminId)
            ?? throw new NotFoundException("Pessoa", adminId);

        if (admin.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
            throw new BadRequestException("Você não pode convidar a si mesmo.");

        var emailJahMembro = await _uow.Pessoas.ObterPorEmailAsync(request.Email);
        if (emailJahMembro is not null && await _uow.GrupoPessoas.EhMembroAsync(emailJahMembro.PessoaID, grupoId))
            throw new ConflictException("Esta pessoa já é membro do grupo.");

        if (await _uow.Convites.ConvitePendenteExisteAsync(grupoId, request.Email))
            throw new ConflictException("Já existe um convite pendente para este email.");

        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId)
            ?? throw new NotFoundException("Grupo", grupoId);

        var convite = new Convite
        {
            GrupoID = grupoId,
            ConvidadoPorID = adminId,
            ConvidadoEmail = request.Email,
            Status = StatusConvite.Pendente,
            DataCriacao = DateTime.UtcNow
        };

        await _uow.Convites.AdicionarAsync(convite);
        await _uow.CommitAsync();

        // Notificar o convidado (somente se já tem conta)
        if (emailJahMembro is not null)
        {
            await _dispatcher.NotificarAsync(
                emailJahMembro.PessoaID,
                TipoNotificacao.ConviteRecebido,
                "Novo convite para grupo",
                $"{admin.Nome} convidou você para o grupo {grupo.Nome}",
                convite.ConviteID.ToString(),
                "Convite");
        }

        return MapearConvite(convite, grupo.Nome, admin.Nome);
    }

    public async Task<IEnumerable<ConviteResponse>> ListarMeusConvitesAsync(int pessoaId)
    {
        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId)
            ?? throw new NotFoundException("Pessoa", pessoaId);

        var convites = await _uow.Convites.ObterConvitesPendentesDoUsuarioAsync(pessoa.Email);

        return convites.Select(c => MapearConvite(c, c.Grupo.Nome, c.ConvidadoPor.Nome));
    }

    public async Task<IEnumerable<ConviteResponse>> ListarConvitesDoGrupoAsync(int adminId, Guid grupoId)
    {
        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem listar os convites do grupo.");

        var convites = await _uow.Convites.ObterConvitesDoGrupoAsync(grupoId);

        return convites.Select(c => MapearConvite(c, c.Grupo.Nome, c.ConvidadoPor.Nome));
    }

    public async Task<ConviteResponse> ResponderAsync(int pessoaId, int conviteId, ResponderConviteRequest request)
    {
        var convite = await _uow.Convites.ObterPorIdComDetalhesAsync(conviteId)
            ?? throw new NotFoundException("Convite", conviteId);

        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId)
            ?? throw new NotFoundException("Pessoa", pessoaId);

        if (!convite.ConvidadoEmail.Equals(pessoa.Email, StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException("Este convite não pertence a você.");

        if (convite.Status != StatusConvite.Pendente)
            throw new BadRequestException("Este convite já foi respondido.");

        if (request.Aceitar)
        {
            if (await _uow.GrupoPessoas.EhMembroAsync(pessoaId, convite.GrupoID))
                throw new ConflictException("Você já é membro deste grupo.");

            var grupoPessoa = new GrupoPessoa
            {
                PessoaID = pessoaId,
                GrupoID = convite.GrupoID,
                Administrador = false,
                DataEntrada = DateTime.UtcNow
            };

            await _uow.GrupoPessoas.AdicionarAsync(grupoPessoa);
            convite.Status = StatusConvite.Aceito;
            convite.DataResposta = DateTime.UtcNow;
            _uow.Convites.Atualizar(convite);
            await _uow.CommitAsync();

            // Notificar todos os membros do grupo
            await _dispatcher.NotificarGrupoAsync(
                convite.GrupoID,
                pessoaId,
                TipoNotificacao.MembroEntrou,
                "Novo membro no grupo",
                $"{pessoa.Nome} entrou no grupo {convite.Grupo.Nome}",
                convite.GrupoID.ToString(),
                "Grupo");
        }
        else
        {
            convite.Status = StatusConvite.Recusado;
            convite.DataResposta = DateTime.UtcNow;
            _uow.Convites.Atualizar(convite);
            await _uow.CommitAsync();

            // Notificar quem convidou
            await _dispatcher.NotificarAsync(
                convite.ConvidadoPorID,
                TipoNotificacao.ConviteRecusado,
                "Convite recusado",
                $"{convite.ConvidadoEmail} recusou o convite para {convite.Grupo.Nome}",
                convite.ConviteID.ToString(),
                "Convite");
        }

        return MapearConvite(convite, convite.Grupo.Nome, convite.ConvidadoPor.Nome);
    }

    public async Task CancelarAsync(int adminId, int conviteId)
    {
        var convite = await _uow.Convites.ObterPorIdComDetalhesAsync(conviteId)
            ?? throw new NotFoundException("Convite", conviteId);

        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, convite.GrupoID);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem cancelar convites.");

        if (convite.Status != StatusConvite.Pendente)
            throw new BadRequestException("Só convites pendentes podem ser cancelados.");

        _uow.Convites.Remover(convite);
        await _uow.CommitAsync();
    }

    private static ConviteResponse MapearConvite(Convite c, string grupoNome, string convidadoPorNome) =>
        new(c.ConviteID, c.GrupoID, grupoNome, convidadoPorNome,
            c.ConvidadoEmail, c.Status.ToString(), c.DataCriacao, c.DataResposta);
}
