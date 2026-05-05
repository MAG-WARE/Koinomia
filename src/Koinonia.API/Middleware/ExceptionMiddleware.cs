using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Koinonia.Domain.Exceptions;

namespace Koinonia.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        string erro;
        string detalhes;

        switch (exception)
        {
            case ValidationException validationEx:
                statusCode = StatusCodes.Status400BadRequest;
                erro = "Erro de validação";
                detalhes = validationEx.Message;
                _logger.LogWarning(exception, "Erro de validação: {Message}", exception.Message);
                break;

            case BadRequestException badRequestEx:
                statusCode = StatusCodes.Status400BadRequest;
                erro = "Requisição inválida";
                detalhes = badRequestEx.Message;
                _logger.LogWarning(exception, "Bad request: {Message}", exception.Message);
                break;

            case InvalidOperationException invalidOpEx:
                statusCode = StatusCodes.Status400BadRequest;
                erro = "Operação inválida";
                detalhes = invalidOpEx.Message;
                _logger.LogWarning(exception, "Operação inválida: {Message}", exception.Message);
                break;

            case NotFoundException notFoundEx:
                statusCode = StatusCodes.Status404NotFound;
                erro = "Recurso não encontrado";
                detalhes = notFoundEx.Message;
                _logger.LogWarning(exception, "Recurso não encontrado: {Message}", exception.Message);
                break;

            case ConflictException conflictEx:
                statusCode = StatusCodes.Status409Conflict;
                erro = "Conflito";
                detalhes = conflictEx.Message;
                _logger.LogWarning(exception, "Conflito: {Message}", exception.Message);
                break;

            case UnauthorizedException unauthorizedEx:
                statusCode = StatusCodes.Status401Unauthorized;
                erro = "Não autorizado";
                detalhes = unauthorizedEx.Message;
                _logger.LogWarning(exception, "Não autorizado: {Message}", exception.Message);
                break;

            case ForbiddenException forbiddenEx:
                statusCode = StatusCodes.Status403Forbidden;
                erro = "Acesso negado";
                detalhes = forbiddenEx.Message;
                _logger.LogWarning(exception, "Acesso negado: {Message}", exception.Message);
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                erro = "Erro interno do servidor";
                detalhes = "Ocorreu um erro inesperado. Tente novamente mais tarde.";
                _logger.LogError(exception, "Erro não tratado: {Message}", exception.Message);
                break;
        }

        context.Response.StatusCode = statusCode;

        var resposta = new { erro, detalhes };
        var json = JsonSerializer.Serialize(resposta, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
