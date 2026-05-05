using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Koinonia.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GerarAccessToken(Pessoa pessoa)
    {
        var secret = _configuration["Jwt:Secret"]!;
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;
        var expiracaoMinutos = int.Parse(_configuration["Jwt:ExpiracaoMinutos"]!);

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, pessoa.PessoaID.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, pessoa.Email),
            new Claim(ClaimTypes.Name, pessoa.Nome),
            new Claim(ClaimTypes.NameIdentifier, pessoa.PessoaID.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiracaoMinutos),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GerarRefreshToken()
    {
        var bytesAleatorios = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytesAleatorios);
        return Convert.ToBase64String(bytesAleatorios);
    }
}
