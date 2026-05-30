using System.Net;
using System.Text.Json;
using ToDo.Core.Exceptions;

namespace ToDo.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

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
            _logger.LogError(ex, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Определяем статус код в зависимости от типа ошибки
        var statusCode = exception switch
        {
            NotFoundException => (int)HttpStatusCode.NotFound,
            // Сюда потом можно добавить ValidationException -> 400 BadRequest
            _ => (int)HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = statusCode;

        var response = new
        {
            StatusCode = statusCode,
            Message = statusCode == 500 ? "Internal Server Error" : exception.Message,
            Detailed = statusCode == 500 ? exception.Message : null // Детали скрываем для 500, но показываем для бизнес-ошибок
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, _jsonOptions));
    }
}