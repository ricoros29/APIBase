namespace Middlewares
{
    /// <summary>
    /// Cada respuesta HTTP desde la aplicación incluirá los encabezados de seguridad especificados
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
            context.Response.Headers.Server = string.Empty;

            await _next(context);
        }
    }
}
