using System.Security.Cryptography;
using FluentValidation;
using Koinonia.Application.DTOs.GrupoToken;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Constants;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class GrupoTokenService : IGrupoTokenService
{
    private readonly IUnitOfWork _uow;
    private readonly IValidator<CriarGrupoTokenRequest> _criarValidator;
    private readonly IValidator<EntrarComCodigoRequest> _entrarValidator;
    private readonly INotificationDispatcher _dispatcher;

    public GrupoTokenService(
        IUnitOfWork uow,
        IValidator<CriarGrupoTokenRequest> criarValidator,
        IValidator<EntrarComCodigoRequest> entrarValidator,
        INotificationDispatcher dispatcher)
    {
        _uow = uow;
        _criarValidator = criarValidator;
        _entrarValidator = entrarValidator;
        _dispatcher = dispatcher;
    }

    public async Task<GrupoTokenResponse> GerarTokenAsync(int adminId, Guid grupoId, CriarGrupoTokenRequest request)
    {
        var resultado = await _criarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem gerar tokens de acesso.");

        await _uow.GrupoTokens.DesativarTokensDoGrupoAsync(grupoId);

        string codigo;
        do
        {
            codigo = GerarCodigo();
        }
        while (await _uow.GrupoTokens.ObterPorCodigoAsync(codigo) is not null);

        var expiracaoHoras = request.ExpiracaoHoras ?? 48;

        var token = new GrupoToken
        {
            GrupoID = grupoId,
            CriadoPorID = adminId,
            Codigo = codigo,
            DataCriacao = DateTime.UtcNow,
            DataExpiracao = DateTime.UtcNow.AddHours(expiracaoHoras),
            Ativo = true,
            Usos = 0,
            LimiteUsos = request.LimiteUsos
        };

        await _uow.GrupoTokens.AdicionarAsync(token);
        await _uow.CommitAsync();

        return MapearToken(token);
    }

    public async Task<GrupoTokenResponse?> ObterTokenAtivoAsync(int adminId, Guid grupoId)
    {
        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem visualizar o token de acesso.");

        var token = await _uow.GrupoTokens.ObterTokenAtivoDoGrupoAsync(grupoId);
        return token is null ? null : MapearToken(token);
    }

    public async Task RevogarTokenAsync(int adminId, Guid grupoId)
    {
        var ehAdmin = await _uow.GrupoPessoas.EhAdminAsync(adminId, grupoId);
        if (!ehAdmin)
            throw new ForbiddenException("Apenas administradores podem revogar tokens de acesso.");

        await _uow.GrupoTokens.DesativarTokensDoGrupoAsync(grupoId);
        await _uow.CommitAsync();
    }

    public async Task<EntrarComCodigoResponse> EntrarComCodigoAsync(int pessoaId, EntrarComCodigoRequest request)
    {
        var resultado = await _entrarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var token = await _uow.GrupoTokens.ObterPorCodigoAsync(request.Codigo.ToUpperInvariant())
            ?? throw new NotFoundException("Código inválido.");

        if (!token.Ativo)
            throw new BadRequestException("Este código foi revogado.");

        if (token.DataExpiracao < DateTime.UtcNow)
            throw new BadRequestException("Este código expirou.");

        if (token.LimiteUsos.HasValue && token.Usos >= token.LimiteUsos.Value)
            throw new BadRequestException("Este código atingiu o limite de usos.");

        if (await _uow.GrupoPessoas.EhMembroAsync(pessoaId, token.GrupoID))
            throw new ConflictException("Você já é membro deste grupo.");

        var grupoPessoa = new GrupoPessoa
        {
            PessoaID = pessoaId,
            GrupoID = token.GrupoID,
            Administrador = false,
            DataEntrada = DateTime.UtcNow
        };

        await _uow.GrupoPessoas.AdicionarAsync(grupoPessoa);
        token.Usos++;
        _uow.GrupoTokens.Atualizar(token);
        await _uow.CommitAsync();

        // Buscar nome da pessoa para a notificação
        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId);
        if (pessoa is not null)
        {
            await _dispatcher.NotificarGrupoAsync(
                token.GrupoID,
                pessoaId,
                TipoNotificacao.MembroEntrou,
                "Novo membro no grupo",
                $"{pessoa.Nome} entrou no grupo {token.Grupo.Nome}",
                token.GrupoID.ToString(),
                "Grupo");
        }

        return new EntrarComCodigoResponse(
            token.GrupoID,
            token.Grupo.Nome,
            $"Você entrou no grupo {token.Grupo.Nome}!");
    }

    private static string GerarCodigo()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var bytes = new byte[6];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        var result = new char[6];
        for (int i = 0; i < 6; i++)
            result[i] = chars[bytes[i] % chars.Length];
        return $"KOI-{new string(result)}";
    }

    private static GrupoTokenResponse MapearToken(GrupoToken t) =>
        new(t.GrupoTokenID, t.GrupoID, t.Codigo, t.DataCriacao,
            t.DataExpiracao, t.Ativo, t.Usos, t.LimiteUsos);
}
