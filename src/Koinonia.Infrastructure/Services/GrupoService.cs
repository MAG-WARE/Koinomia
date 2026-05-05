using FluentValidation;
using Koinonia.Application.DTOs.Group;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Constants;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class GrupoService : IGrupoService
{
    private readonly IUnitOfWork _uow;
    private readonly IValidator<CriarGrupoRequest> _criarValidator;
    private readonly IValidator<AtualizarGrupoRequest> _atualizarValidator;
    private readonly INotificationDispatcher _dispatcher;

    public GrupoService(
        IUnitOfWork uow,
        IValidator<CriarGrupoRequest> criarValidator,
        IValidator<AtualizarGrupoRequest> atualizarValidator,
        INotificationDispatcher dispatcher)
    {
        _uow = uow;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
        _dispatcher = dispatcher;
    }

    public async Task<GrupoResponse> CriarAsync(int pessoaId, CriarGrupoRequest request)
    {
        var resultado = await _criarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var grupo = new Grupo
        {
            GrupoID = Guid.NewGuid(),
            CriadorID = pessoaId,
            Nome = request.Nome,
            Descricao = request.Descricao,
            Publico = request.Publico,
            DataCriacao = DateTime.UtcNow
        };

        await _uow.Grupos.AdicionarAsync(grupo);

        var grupoPessoa = new GrupoPessoa
        {
            PessoaID = pessoaId,
            GrupoID = grupo.GrupoID,
            Administrador = true,
            DataEntrada = DateTime.UtcNow
        };

        await _uow.GrupoPessoas.AdicionarAsync(grupoPessoa);
        await _uow.CommitAsync();

        return new GrupoResponse(
            grupo.GrupoID, grupo.Nome, grupo.Descricao,
            grupo.Publico, grupo.CriadorID, grupo.DataCriacao, 1);
    }

    public async Task<IEnumerable<GrupoResponse>> ListarMeusGruposAsync(int pessoaId)
    {
        var grupos = await _uow.Grupos.ObterGruposDaPessoaAsync(pessoaId);

        var resultado = new List<GrupoResponse>();
        foreach (var grupo in grupos)
        {
            var total = await _uow.GrupoPessoas.ContarMembrosAsync(grupo.GrupoID);
            resultado.Add(new GrupoResponse(
                grupo.GrupoID, grupo.Nome, grupo.Descricao,
                grupo.Publico, grupo.CriadorID, grupo.DataCriacao, total));
        }

        return resultado;
    }

    public async Task<GrupoDetalheResponse> ObterPorIdAsync(int pessoaId, Guid grupoId)
    {
        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId);

        if (grupo is null)
            throw new NotFoundException("Grupo", grupoId);

        var ehMembro = await _uow.GrupoPessoas.EhMembroAsync(pessoaId, grupoId);

        if (!ehMembro && !grupo.Publico)
            throw new NotFoundException("Grupo", grupoId);

        var membros = grupo.Membros.Select(gp => new MembroResponse(
            gp.PessoaID, gp.Pessoa.Nome, gp.Pessoa.Email,
            gp.Administrador, gp.DataEntrada)).ToList();

        return new GrupoDetalheResponse(
            grupo.GrupoID, grupo.Nome, grupo.Descricao,
            grupo.Publico, grupo.CriadorID, grupo.Criador?.Nome ?? string.Empty,
            grupo.DataCriacao, membros.Count, membros);
    }

    public async Task<GrupoResponse> AtualizarAsync(int pessoaId, Guid grupoId, AtualizarGrupoRequest request)
    {
        var resultado = await _atualizarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId)
            ?? throw new NotFoundException("Grupo", grupoId);

        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(pessoaId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem atualizar o grupo.");

        grupo.Nome = request.Nome;
        grupo.Descricao = request.Descricao;
        grupo.Publico = request.Publico;

        _uow.Grupos.Atualizar(grupo);
        await _uow.CommitAsync();

        var total = await _uow.GrupoPessoas.ContarMembrosAsync(grupoId);

        return new GrupoResponse(
            grupo.GrupoID, grupo.Nome, grupo.Descricao,
            grupo.Publico, grupo.CriadorID, grupo.DataCriacao, total);
    }

    public async Task DeletarAsync(int pessoaId, Guid grupoId)
    {
        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId)
            ?? throw new NotFoundException("Grupo", grupoId);

        if (grupo.CriadorID != pessoaId)
            throw new ForbiddenException("Apenas o criador pode deletar o grupo.");

        foreach (var membro in grupo.Membros.ToList())
            _uow.GrupoPessoas.Remover(membro);

        _uow.Grupos.Remover(grupo);
        await _uow.CommitAsync();
    }

    public async Task<IEnumerable<MembroResponse>> ListarMembrosAsync(int pessoaId, Guid grupoId)
    {
        var ehMembro = await _uow.GrupoPessoas.EhMembroAsync(pessoaId, grupoId);
        if (!ehMembro)
            throw new NotFoundException("Grupo", grupoId);

        var membros = await _uow.GrupoPessoas.ObterMembrosPorGrupoAsync(grupoId);

        return membros.Select(gp => new MembroResponse(
            gp.PessoaID, gp.Pessoa.Nome, gp.Pessoa.Email,
            gp.Administrador, gp.DataEntrada));
    }

    public async Task SairDoGrupoAsync(int pessoaId, Guid grupoId)
    {
        var grupoPessoa = await _uow.GrupoPessoas.ObterAsync(pessoaId, grupoId)
            ?? throw new NotFoundException("Você não é membro deste grupo.");

        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId)
            ?? throw new NotFoundException("Grupo", grupoId);

        if (grupo.CriadorID == pessoaId)
            throw new InvalidOperationException(
                "O criador não pode sair do grupo. Transfira a propriedade ou delete o grupo.");

        // Se for o último admin, promove o membro mais antigo
        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(pessoaId, grupoId);
        if (ehAdmin)
        {
            var admins = grupo.Membros.Where(m => m.Administrador && m.PessoaID != pessoaId).ToList();
            if (!admins.Any())
            {
                var membroMaisAntigo = grupo.Membros
                    .Where(m => m.PessoaID != pessoaId)
                    .OrderBy(m => m.DataEntrada)
                    .FirstOrDefault();

                if (membroMaisAntigo is not null)
                    membroMaisAntigo.Administrador = true;
            }
        }

        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId);
        _uow.GrupoPessoas.Remover(grupoPessoa);
        await _uow.CommitAsync();

        // Notificar admins do grupo
        var adminsDoGrupo = grupo.Membros
            .Where(m => m.Administrador && m.PessoaID != pessoaId)
            .ToList();

        foreach (var admin in adminsDoGrupo)
        {
            await _dispatcher.NotificarAsync(
                admin.PessoaID,
                TipoNotificacao.MembroSaiu,
                "Membro saiu do grupo",
                $"{pessoa?.Nome ?? "Um membro"} saiu do grupo {grupo.Nome}",
                grupoId.ToString(),
                "Grupo");
        }
    }

    public async Task RemoverMembroAsync(int adminId, Guid grupoId, int membroId)
    {
        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem remover membros.");

        var grupo = await _uow.Grupos.ObterPorIdComMembrosAsync(grupoId)
            ?? throw new NotFoundException("Grupo", grupoId);

        if (grupo.CriadorID == membroId)
            throw new ForbiddenException("Não é possível remover o criador do grupo.");

        if (adminId == membroId)
            throw new InvalidOperationException("Use 'sair do grupo' para remover a si mesmo.");

        var grupoPessoa = await _uow.GrupoPessoas.ObterAsync(membroId, grupoId)
            ?? throw new NotFoundException("Membro não encontrado neste grupo.");

        var nomeGrupo = grupo.Nome;
        _uow.GrupoPessoas.Remover(grupoPessoa);
        await _uow.CommitAsync();

        // Notificar o membro removido
        await _dispatcher.NotificarAsync(
            membroId,
            TipoNotificacao.MembroRemovido,
            "Você foi removido de um grupo",
            $"Você foi removido do grupo {nomeGrupo}",
            grupoId.ToString(),
            "Grupo");
    }
}
