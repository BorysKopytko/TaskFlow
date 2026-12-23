namespace TaskFlow.Api.Middleware
{
    public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            // Клієнт сам розірвав з'єднання: це не помилка сервера
            if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
            {
                logger.LogInformation("Request {Path} was cancelled by the client", context.Request.Path);
                return true;
            }

            var (status, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
                BusinessRuleException => (StatusCodes.Status400BadRequest, "Business rule violated"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            else
                logger.LogWarning("{ExceptionType}: {Message}", exception.GetType().Name, exception.Message);

            context.Response.StatusCode = status;

            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    // Деталі 500 клієнту не віддаємо: вони лише в логах
                    Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message
                }
            });
        }
    }
}
