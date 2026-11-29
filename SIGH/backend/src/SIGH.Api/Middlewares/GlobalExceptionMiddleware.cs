using SIGH.Application.Common.Authorization;
using System.Net;
using System.Security;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SIGH.Domain.Exceptions;

namespace SIGH.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            if (ex is ValidationException)
                _logger.LogWarning("Request recusado pela validação: {Path}", context.Request.Path);
            else
                _logger.LogError(ex, "Exceção capturada pelo GlobalExceptionMiddleware: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Instance = context.Request.Path,
            Extensions = { ["requestId"] = context.TraceIdentifier }
        };

        if (context.Response.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
        {
            problemDetails.Extensions["correlationId"] = correlationId.ToString();
        }

        switch (exception)
        {
            // Corpo acima de Kestrel MaxRequestBodySize ou do limite do multipart (FormOptions).
            case BadHttpRequestException badRequestEx when badRequestEx.StatusCode == StatusCodes.Status413PayloadTooLarge:
            case InvalidDataException invalidDataEx when invalidDataEx.Message.Contains("body length limit", StringComparison.OrdinalIgnoreCase):
                context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
                problemDetails.Status = StatusCodes.Status413PayloadTooLarge;
                problemDetails.Title = "Arquivo muito grande";
                problemDetails.Detail = "O arquivo ou a requisição excede o tamanho máximo permitido.";
                break;

            case CompanyRequiredException companyRequired:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Title = "Escolha uma empresa";
                problemDetails.Detail = companyRequired.Message;
                problemDetails.Extensions["code"] = CompanyRequiredException.ErrorCode;
                break;

            case SIGH.Application.Users.CreateUser.ExistingUserCanBeLinkedException linkable:
                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                problemDetails.Status = (int)HttpStatusCode.Conflict;
                problemDetails.Title = "Usuário já existe";
                problemDetails.Detail = linkable.Message;
                problemDetails.Extensions["code"] = SIGH.Application.Users.CreateUser.ExistingUserCanBeLinkedException.ErrorCode;
                problemDetails.Extensions["canLink"] = true;
                break;

            case CompanyNotAccessibleException companyNotAccessible:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                problemDetails.Title = "Recurso Não Encontrado";
                problemDetails.Detail = companyNotAccessible.Message;
                problemDetails.Extensions["code"] = CompanyNotAccessibleException.ErrorCode;
                break;

            case BusinessRuleValidationException businessEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Title = "Violação de Regra de Negócio";
                problemDetails.Detail = businessEx.Message;
                if (!string.IsNullOrEmpty(businessEx.Details))
                {
                    problemDetails.Extensions["details"] = businessEx.Details;
                }
                break;

            case ValidationException validationEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Title = "Erro de Validação de Parâmetros";
                // As mensagens dos validadores no detail: é o que a tela mostra (o front lê o detail primeiro).
                var messages = validationEx.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
                problemDetails.Detail = messages.Count > 0 ? string.Join(" ", messages) : "Um ou mais erros de validação ocorreram.";

                var errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );
                problemDetails.Extensions["validationErrors"] = errors;
                break;

            case UnauthorizedAccessException unauthorizedEx:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                problemDetails.Status = (int)HttpStatusCode.Unauthorized;
                problemDetails.Title = "Não Autorizado";
                problemDetails.Detail = string.IsNullOrWhiteSpace(unauthorizedEx.Message)
                    ? "Acesso não autorizado ao recurso solicitado."
                    : unauthorizedEx.Message;
                break;

            case SecurityException securityEx:
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                problemDetails.Status = (int)HttpStatusCode.Forbidden;
                problemDetails.Title = "Acesso Proibido";
                problemDetails.Detail = string.IsNullOrWhiteSpace(securityEx.Message)
                    ? "Permissões insuficientes para executar esta operação."
                    : securityEx.Message;
                break;

            case KeyNotFoundException keyNotFoundEx:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                problemDetails.Title = "Recurso Não Encontrado";
                problemDetails.Detail = keyNotFoundEx.Message;
                break;

            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                problemDetails.Title = "Erro Interno no Servidor";
                problemDetails.Detail = "Ocorreu um erro inesperado no processamento da solicitação.";
                break;
        }

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(problemDetails, jsonOptions);

        return context.Response.WriteAsync(json);
    }
}
