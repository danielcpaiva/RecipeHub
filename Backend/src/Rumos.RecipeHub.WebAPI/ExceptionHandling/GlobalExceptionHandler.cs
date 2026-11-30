using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Services.Exceptions;

namespace Rumos.RecipeHub.WebAPI.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            InvalidCredentialsException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ServiceForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
            ServiceNotFoundException => (StatusCodes.Status404NotFound, "Not found"),
            ServiceException => (StatusCodes.Status400BadRequest, "Bad request"),
            DomainException => (StatusCodes.Status400BadRequest, "Bad request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        httpContext.Response.StatusCode = statusCode;

        var detail = statusCode == StatusCodes.Status500InternalServerError
            ? "An unexpected error occurred."
            : exception.Message;

        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            },
            cancellationToken);

        return true;
    }
}

/*
 O Detail recebe o texto que foi passado no construtor da exception, através de exception.Message.

O caminho
O serviço lança a exception com a mensagem no construtor:
throw new ServiceException("User data is required.");
public class ServiceException(string message) : Exception(message);
O parâmetro message fica guardado na propriedade Exception.Message.

O handler lê essa propriedade e mete-a em detail, desde que não seja um erro 500:

ServiceException cai no caso de status 400, por isso detail fica igual a exception.Message.

Exemplo concreto
RegisterAsync com request == null produz este JSON:

{
  "status": 400,
  "title": "Bad request",
  "detail": "User data is required."
}

title vem do switch ("Bad request").
detail vem de exception.Message ("User data is required.").

No 500 a mensagem da exception não vai para o Detail. O handler substitui-a por um texto genérico para não expor detalhes internos.
 */