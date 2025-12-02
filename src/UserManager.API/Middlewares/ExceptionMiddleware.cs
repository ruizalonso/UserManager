using System.Net;
using System.Text.Json;
using UserManager.Domain.Common;

namespace UserManager.API.Middlewares;

/// <summary>
/// Middleware para el manejo global de excepciones.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió un error inesperado.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = Result.Failure(_env.IsDevelopment() 
            ? $"Error interno: {exception.Message} - {exception.StackTrace}" 
            : "Ocurrió un error interno en el servidor.");

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}
