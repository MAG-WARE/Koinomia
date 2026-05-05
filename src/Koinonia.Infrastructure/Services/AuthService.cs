using FluentValidation;
using Koinonia.Application.DTOs.Auth;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Koinonia.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;
    private readonly IValidator<RegistroRequest> _registroValidator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<AtualizarPerfilRequest> _perfilValidator;

    public AuthService(
        IUnitOfWork uow,
        ITokenService tokenService,
        IConfiguration configuration,
        IValidator<RegistroRequest> registroValidator,
        IValidator<LoginRequest> loginValidator,
        IValidator<AtualizarPerfilRequest> perfilValidator)
    {
        _uow = uow;
        _tokenService = tokenService;
        _configuration = configuration;
        _registroValidator = registroValidator;
        _loginValidator = loginValidator;
        _perfilValidator = perfilValidator;
    }

    public async Task<AuthResponse> RegistrarAsync(RegistroRequest request)
    {
        var resultado = await _registroValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        if (await _uow.Pessoas.EmailExisteAsync(request.Email))
            throw new ConflictException($"Já existe uma conta com o e-mail '{request.Email}'.");

        var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        var pessoa = new Pessoa
        {
            Nome = request.Nome,
            Email = request.Email,
            Senha = senhaHash,
            DataCriacao = DateTime.UtcNow
        };

        await _uow.Pessoas.AdicionarAsync(pessoa);
        await _uow.CommitAsync();

        return await GerarEPersistirTokensAsync(pessoa);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var resultado = await _loginValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var pessoa = await _uow.Pessoas.ObterPorEmailAsync(request.Email);

        if (pessoa is null || !BCrypt.Net.BCrypt.Verify(request.Senha, pessoa.Senha))
            throw new UnauthorizedException("Credenciais inválidas.");

        await _uow.RefreshTokens.RevogarTokensDaPessoaAsync(pessoa.PessoaID);

        return await GerarEPersistirTokensAsync(pessoa);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var tokenEntidade = await _uow.RefreshTokens.ObterPorTokenAsync(refreshToken);

        if (tokenEntidade is null || tokenEntidade.Revogado || tokenEntidade.DataExpiracao < DateTime.UtcNow)
            throw new UnauthorizedException("Token inválido ou expirado.");

        tokenEntidade.Revogado = true;
        _uow.RefreshTokens.Atualizar(tokenEntidade);

        var pessoa = await _uow.Pessoas.ObterPorIdAsync(tokenEntidade.PessoaID)
            ?? throw new NotFoundException("Pessoa", tokenEntidade.PessoaID);

        return await GerarEPersistirTokensAsync(pessoa);
    }

    public async Task LogoutAsync(int pessoaId)
    {
        await _uow.RefreshTokens.RevogarTokensDaPessoaAsync(pessoaId);
        await _uow.CommitAsync();
    }

    public async Task<PerfilResponse> ObterPerfilAsync(int pessoaId)
    {
        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId)
            ?? throw new NotFoundException("Pessoa", pessoaId);

        return new PerfilResponse(pessoa.PessoaID, pessoa.Nome, pessoa.Email, pessoa.DataCriacao);
    }

    public async Task<PerfilResponse> AtualizarPerfilAsync(int pessoaId, AtualizarPerfilRequest request)
    {
        var resultado = await _perfilValidator.ValidateAsync(request);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var pessoa = await _uow.Pessoas.ObterPorIdAsync(pessoaId)
            ?? throw new NotFoundException("Pessoa", pessoaId);

        pessoa.Nome = request.Nome;
        _uow.Pessoas.Atualizar(pessoa);
        await _uow.CommitAsync();

        return new PerfilResponse(pessoa.PessoaID, pessoa.Nome, pessoa.Email, pessoa.DataCriacao);
    }

    // --- Privado ---

    private async Task<AuthResponse> GerarEPersistirTokensAsync(Pessoa pessoa)
    {
        var accessToken = _tokenService.GerarAccessToken(pessoa);
        var refreshToken = _tokenService.GerarRefreshToken();
        var refreshDias = int.Parse(_configuration["Jwt:RefreshExpiracaoDias"]!);

        var tokenEntidade = new RefreshToken
        {
            PessoaID = pessoa.PessoaID,
            Token = refreshToken,
            DataCriacao = DateTime.UtcNow,
            DataExpiracao = DateTime.UtcNow.AddDays(refreshDias),
            Revogado = false
        };

        await _uow.RefreshTokens.AdicionarAsync(tokenEntidade);
        await _uow.CommitAsync();

        return new AuthResponse(pessoa.PessoaID, pessoa.Nome, pessoa.Email, accessToken, refreshToken);
    }
}
