using FluentValidation.Results;
using UWI_UI.Resources.Exceptions;
using UWI_UI.Resources.Models;

using ValidationResult = UWI_UI.Resources.Models.Error;

namespace UWI_UI.Resources.Exceptions
{
    public class ValidationException : BaseException
    {
        public ValidationException()
            : base("One or more validation failures have occurred.")
        {
            
        }

        public ValidationException(IEnumerable<ValidationFailure> failures)
            : this()
        {
            var errors = failures.GroupBy(e => e.PropertyName, e => e, (name, failure) => new { Key = name, Validation = failure });

            foreach (var error in errors)
            {
                Errors.Add(new Result
                {
                    field = error.Key,
                    errors = error.Validation.Select(x => new ValidationResult(error.Key) { code = x.ErrorCode, message = x.ErrorMessage }).ToList()
                });
            }
        }        
    }
}
