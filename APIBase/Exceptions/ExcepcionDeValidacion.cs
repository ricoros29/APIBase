
using FluentValidation.Results;

namespace Exceptions
{
    public class ExcepcionDeValidacion : Exception
    {
        public List<string> errors { get; set; } = [];

        public ExcepcionDeValidacion(ValidationResult validationResult)
        {
            foreach (var errorDeValidacion in validationResult.Errors)
            {
               errors.Add(errorDeValidacion.ErrorMessage);
            }
        }

        public ExcepcionDeValidacion(string message)
        {
            errors.Add($"{message}");
        }
    }
}
