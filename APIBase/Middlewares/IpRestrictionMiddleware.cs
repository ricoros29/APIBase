namespace Middlewares
{
    public class IpRestrictionMiddleware
    {
        private readonly IConfiguration _configuration;
        private readonly RequestDelegate _next;
        private readonly List<string>? _allowedIPs;

        public IpRestrictionMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
            _allowedIPs = _configuration.GetSection("AllowedIPs").Get<List<string>>();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? ip = context.Connection.RemoteIpAddress?.ToString();

            if (ip == null || (_allowedIPs != null && !_allowedIPs.Contains(ip)))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                await context.Response.WriteAsync($"Dirección IP prohibida.");

                return; // No continuar con el resto del pipeline
            }
            await _next(context);
        }
    }
}
