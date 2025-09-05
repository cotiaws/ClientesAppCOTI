using ClientesApp.Domain.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace ClientesApp.API.Middlewares
{
    /// <summary>
    /// Middleware para tratamento global de erros na aplicação.
    /// </summary>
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
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex, ILogger logger)
        {
            context.Response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            var errors = new List<string>();

            switch (ex)
            {
                case ClienteNaoEncontradoException:
                    statusCode = HttpStatusCode.NotFound;
                    errors.Add(ex.Message);
                    break;

                case CpfJaCadastradoException:
                case EmailJaCadastradoException:
                    statusCode = HttpStatusCode.Conflict;
                    errors.Add(ex.Message);
                    break;

                case ValidationException validationEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errors.AddRange(validationEx.Errors.Select(e => e.ErrorMessage));
                    break;

                default:
                    errors.Add("Ocorreu um erro interno no servidor.");
                    logger.LogError(ex, "Erro inesperado: {Message}", ex.Message);
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Errors = errors
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
