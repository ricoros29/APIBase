namespace Middlewares
{
    /// <summary>
    /// Cada solicitud se registra en la consola, proporcionando visibilidad sobre cómo se manejan las solicitudes dentro de la aplicación.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation($"Handling request: {context.Request.Method} {context.Request.Path}");

            await _next(context);

            stopwatch.Stop();
            _logger.LogInformation($"Finished handling request. Time taken: {stopwatch.ElapsedMilliseconds}ms");
        }
    }
}
