using APIBase.Dtos;
using Asp.Versioning;
using Exceptions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.UnitOfWork;
using Swashbuckle.AspNetCore.Annotations;

namespace APIBase.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Bad Request", typeof(List<string>))]
    [SwaggerResponse(StatusCodes.Status403Forbidden, "IP Address Forbidden")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Not Found")]
    [SwaggerResponse(StatusCodes.Status429TooManyRequests, "Too Many Requests")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal Server Error")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        public WeatherForecastController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        [SwaggerOperation(Summary = "Devuelve pronósticos de tiempo.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Successfull", typeof(List<WeatherForecast>))]
        public IEnumerable<WeatherForecast> Get()
        {
            try
            {
                //var failures = new List<ValidationFailure> { new("name", "Dato obligatorio 1."), new("name2", "Dato obligatorio 2.") };
                //var validationresult = new ValidationResult(failures);
                //throw new ExcepcionDeValidacion(validationresult);

                var unit = new UnitOfWork(_context);
                unit._students?.Add(new Student { Id = 1, FirstName = "Pedro", LastName = "López", Address = "123 Main St" });
                unit.Courses?.Add(new Course { Id = 1, Name = ".Net", });
                unit.Save();

                return Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
                .ToArray();
            }
            catch (Exception)
            {
                throw;
            }
            
        }

    }
}
