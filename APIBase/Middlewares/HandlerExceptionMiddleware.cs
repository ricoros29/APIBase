using Exceptions;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Middlewares
{
    public class HandlerExceptionMiddleware
    {
        private readonly RequestDelegate next;

        public HandlerExceptionMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context) {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await ManejarExcepcion(context, ex);
            }
        }


        private Task ManejarExcepcion(HttpContext context, Exception exception) 
        { 
            HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var resultado = string.Empty;

            switch (exception)
            {
                case ExcepcionNoEncontrado:
                    httpStatusCode = HttpStatusCode.NotFound;
                    break;
                case ExcepcionDeValidacion excepcionDeValidacion:
                    httpStatusCode = HttpStatusCode.BadRequest;
                    resultado = JsonSerializer.Serialize(excepcionDeValidacion.errors);
                    break;
                default:
                    //Comentar línea siguiente para producción.
                    resultado = JsonSerializer.Serialize(exception.InnerException?.Message?? exception.Message);
                    break;
            }

            context.Response.StatusCode = (int)httpStatusCode;
            return context.Response.WriteAsync(resultado);
        }
    }

    public static class ManejadorExcepcionesMiddlewareExtensions
    {
        public static IApplicationBuilder UseManejadorExcepciones(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HandlerExceptionMiddleware>();
        }
    }

}
