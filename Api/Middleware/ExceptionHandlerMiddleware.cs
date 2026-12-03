using Autenticul.Gaming.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace Autenticul.Gaming.Api.Middleware
{
    /// <summary>
    /// Transformă excepțiile în răspunsuri JSON de forma { "error": "...", "errors": [...] }.
    /// Erorile neprevăzute nu își expun detaliile către client; se scriu în jurnal.
    /// </summary>
    public class ExceptionHandlerMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                await ConvertException(context, ex);
            }
        }

        private Task ConvertException(HttpContext context, Exception exception)
        {
            HttpStatusCode status;
            object body;

            switch (exception)
            {
                case ValidationException validationException:
                    status = HttpStatusCode.BadRequest;
                    body = new { error = "Unele câmpuri nu sunt completate corect.", errors = validationException.ValdationErrors };
                    break;
                case BadRequestException badRequestException:
                    status = HttpStatusCode.BadRequest;
                    body = new { error = badRequestException.Message };
                    break;
                case NotFoundException:
                    status = HttpStatusCode.NotFound;
                    body = new { error = "Nu am găsit ce ai căutat." };
                    break;
                default:
                    _logger.LogError(exception, "Eroare neprevăzută la {Method} {Path}", context.Request.Method, context.Request.Path);
                    status = HttpStatusCode.InternalServerError;
                    body = new { error = "A apărut o eroare. Încearcă din nou puțin mai târziu." };
                    break;
            }

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json; charset=utf-8";
            return context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
        }
    }
}
