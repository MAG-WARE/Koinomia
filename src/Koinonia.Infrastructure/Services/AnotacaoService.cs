using FluentValidation;
using Koinonia.Application.DTOs.Anotacao;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Constants;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class AnotacaoService : IAnotacaoService
{
    private readonly IUnitOfWork _uow;
    private readonly IValidator<CriarAnotacaoRequest> _criarValidator;
    private readonly IValidator<AtualizarAnotacaoRequest> _atualizarValidator;
    private readonly INotificationDispatcher _dispatcher;

    public AnotacaoService(
        IUnitOfWork uow,
        IValidator<CriarAnotacaoRequest> criarValidator,
        IValidator<AtualizarAnotacaoRequest> atualizarValidator,
        INotificationDispatcher dispatcher)
    {
        _uow = uow;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
        _dispatcher = dispatcher;
    }

    public async Task<AnotacaoResponse> CriarAsync(int autorId, CriarAnotacaoRequest request)
    {
        var resultado = await _criarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        if (request.GrupoID.HasValue)
        {
            var membro = await _uow.GrupoPessoas.ObterAsync(autorId, request.GrupoID.Value);
            if (membro == null)
                throw new ForbiddenException("Você não é membro deste grupo.");
        }

        var anotacao = new Anotacao
        {
            AnotacaoID = Guid.NewGuid(),
            AutorID = autorId,
            GrupoID = request.GrupoID,
            LivroId = request.LivroId,
            Capitulo = request.Capitulo,
            Versiculo = request.Versiculo,
            Texto = request.Texto,
            VersiculoTexto = request.VersiculoTexto,
            Publica = request.Publica,
            DataCriacao = DateTime.UtcNow
        };

        await _uow.Anotacoes.AdicionarAsync(anotacao);
        await _uow.CommitAsync();

        if (request.GrupoID.HasValue && request.Publica)
        {
            var autor = await _uow.Pessoas.ObterPorIdAsync(autorId);
            var livroNome = ObterNomeLivro(request.LivroId);
            await _dispatcher.NotificarGrupoAsync(
                request.GrupoID.Value,
                autorId,
                TipoNotificacao.AnotacaoCompartilhada,
                "Nova anotação compartilhada",
                $"{autor?.Nome} compartilhou uma anotação em {livroNome} {request.Capitulo}:{request.Versiculo}.",
                anotacao.AnotacaoID.ToString(),
                "Anotacao");
        }

        var anotacaoComDados = await _uow.Anotacoes.ObterPorIdComReacoesAsync(anotacao.AnotacaoID);
        return MapearParaResponse(anotacaoComDados!);
    }

    public async Task<IEnumerable<AnotacaoResponse>> ObterMinhasAsync(int pessoaId)
    {
        var anotacoes = await _uow.Anotacoes.ObterMinhasAnotacoesAsync(pessoaId);
        return anotacoes.Select(MapearParaResponse);
    }

    public async Task<IEnumerable<AnotacaoResponse>> ObterPorGrupoAsync(int pessoaId, Guid grupoId)
    {
        var membro = await _uow.GrupoPessoas.ObterAsync(pessoaId, grupoId);
        if (membro == null)
            throw new ForbiddenException("Você não é membro deste grupo.");

        var anotacoes = await _uow.Anotacoes.ObterPorGrupoAsync(grupoId);
        return anotacoes.Select(MapearParaResponse);
    }

    public async Task<IEnumerable<AnotacaoResponse>> ObterPorVersiculoAsync(
        int pessoaId, int livroId, int capitulo, int versiculo)
    {
        var anotacoes = await _uow.Anotacoes.ObterPorVersiculoAsync(livroId, capitulo, versiculo, pessoaId);
        return anotacoes.Select(MapearParaResponse);
    }

    public async Task<AnotacaoResponse> AtualizarAsync(int pessoaId, Guid anotacaoId, AtualizarAnotacaoRequest request)
    {
        var resultado = await _atualizarValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var anotacao = await _uow.Anotacoes.ObterPorIdComReacoesAsync(anotacaoId)
            ?? throw new NotFoundException("Anotação não encontrada.");

        if (anotacao.AutorID != pessoaId)
            throw new ForbiddenException("Você não pode editar a anotação de outro usuário.");

        anotacao.Texto = request.Texto;
        anotacao.Publica = request.Publica;
        anotacao.DataAtualizacao = DateTime.UtcNow;

        _uow.Anotacoes.Atualizar(anotacao);
        await _uow.CommitAsync();

        return MapearParaResponse(anotacao);
    }

    public async Task DeletarAsync(int pessoaId, Guid anotacaoId)
    {
        var anotacao = await _uow.Anotacoes.ObterPorIdComReacoesAsync(anotacaoId)
            ?? throw new NotFoundException("Anotação não encontrada.");

        if (anotacao.AutorID != pessoaId)
            throw new ForbiddenException("Você não pode deletar a anotação de outro usuário.");

        _uow.Anotacoes.Remover(anotacao);
        await _uow.CommitAsync();
    }

    public async Task ToggleReacaoAsync(int pessoaId, Guid anotacaoId, TipoReacao tipo)
    {
        var anotacao = await _uow.Anotacoes.ObterPorIdComReacoesAsync(anotacaoId)
            ?? throw new NotFoundException("Anotação não encontrada.");

        var temAcesso = anotacao.AutorID == pessoaId ||
            (anotacao.Publica && anotacao.GrupoID.HasValue &&
             await _uow.GrupoPessoas.ObterAsync(pessoaId, anotacao.GrupoID.Value) != null);

        if (!temAcesso)
            throw new ForbiddenException("Você não tem acesso a esta anotação.");

        var reacaoExistente = await _uow.AnotacaoReacoes.ObterReacaoAsync(anotacaoId, pessoaId, tipo);

        if (reacaoExistente != null)
        {
            _uow.AnotacaoReacoes.Remover(reacaoExistente);
        }
        else
        {
            var novaReacao = new AnotacaoReacao
            {
                AnotacaoID = anotacaoId,
                PessoaID = pessoaId,
                Tipo = tipo,
                DataCriacao = DateTime.UtcNow
            };
            await _uow.AnotacaoReacoes.AdicionarAsync(novaReacao);
        }

        await _uow.CommitAsync();
    }

    private static AnotacaoResponse MapearParaResponse(Anotacao anotacao) =>
        new(
            anotacao.AnotacaoID,
            anotacao.AutorID,
            anotacao.Autor?.Nome ?? string.Empty,
            anotacao.LivroId,
            ObterNomeLivro(anotacao.LivroId),
            anotacao.Capitulo,
            anotacao.Versiculo,
            anotacao.Texto,
            anotacao.VersiculoTexto,
            anotacao.GrupoID,
            anotacao.Grupo?.Nome,
            anotacao.Publica,
            anotacao.Reacoes.Select(r => new ReacaoResponse(r.PessoaID, r.Pessoa?.Nome ?? string.Empty, r.Tipo)),
            anotacao.DataCriacao,
            anotacao.DataAtualizacao
        );

    private static string ObterNomeLivro(int livroId) => livroId switch
    {
        1 => "Gênesis", 2 => "Êxodo", 3 => "Levítico", 4 => "Números", 5 => "Deuteronômio",
        6 => "Josué", 7 => "Juízes", 8 => "Rute", 9 => "1 Samuel", 10 => "2 Samuel",
        11 => "1 Reis", 12 => "2 Reis", 13 => "1 Crônicas", 14 => "2 Crônicas", 15 => "Esdras",
        16 => "Neemias", 17 => "Ester", 18 => "Jó", 19 => "Salmos", 20 => "Provérbios",
        21 => "Eclesiastes", 22 => "Cantares", 23 => "Isaías", 24 => "Jeremias", 25 => "Lamentações",
        26 => "Ezequiel", 27 => "Daniel", 28 => "Oseias", 29 => "Joel", 30 => "Amós",
        31 => "Obadias", 32 => "Jonas", 33 => "Miquéias", 34 => "Naum", 35 => "Habacuque",
        36 => "Sofonias", 37 => "Ageu", 38 => "Zacarias", 39 => "Malaquias",
        40 => "Mateus", 41 => "Marcos", 42 => "Lucas", 43 => "João", 44 => "Atos",
        45 => "Romanos", 46 => "1 Coríntios", 47 => "2 Coríntios", 48 => "Gálatas", 49 => "Efésios",
        50 => "Filipenses", 51 => "Colossenses", 52 => "1 Tessalonicenses", 53 => "2 Tessalonicenses",
        54 => "1 Timóteo", 55 => "2 Timóteo", 56 => "Tito", 57 => "Filemom", 58 => "Hebreus",
        59 => "Tiago", 60 => "1 Pedro", 61 => "2 Pedro", 62 => "1 João", 63 => "2 João",
        64 => "3 João", 65 => "Judas", 66 => "Apocalipse",
        _ => $"Livro {livroId}"
    };
}
