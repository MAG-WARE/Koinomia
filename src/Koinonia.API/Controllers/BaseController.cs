using System.Security.Claims;
using Koinonia.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected int ObterPessoaId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedException("Token inválido."));
}
