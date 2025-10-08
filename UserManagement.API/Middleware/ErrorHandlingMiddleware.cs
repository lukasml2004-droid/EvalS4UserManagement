using System.Net;
using System.Text.Json;

namespace UserManagement.API.Middleware
{
    /// <summary>
    /// Middleware pour gérer toutes les erreurs de manière centralisée
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Passer au middleware suivant
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log l'erreur
                _logger.LogError(ex, "An error occurred: {Message}", ex.Message);

                // Gérer l'erreur et retourner une réponse appropriée
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Définir le type de contenu
            context.Response.ContentType = "application/json";

            // Définir le code de statut selon le type d'erreur
            var statusCode = exception switch
            {
                NotFoundException => HttpStatusCode.NotFound,
                ValidationException => HttpStatusCode.BadRequest,
                UnauthorizedException => HttpStatusCode.Unauthorized,
                _ => HttpStatusCode.InternalServerError
            };

            context.Response.StatusCode = (int)statusCode;

            // Créer la réponse d'erreur
            var response = new
            {
                success = false,
                message = exception.Message,
                statusCode = (int)statusCode,
                timestamp = DateTime.UtcNow
            };

            // Sérialiser et écrire la réponse
            var jsonResponse = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(jsonResponse);
        }
    }

    // Exceptions personnalisées
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}