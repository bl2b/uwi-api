using FluentValidation;
using MediatR;
using UWI_UI.Resources.Exceptions;

using ValidationException = UWI_UI.Resources.Exceptions.ValidationException;
using UWI_UI.Resources.Exceptions;

namespace UWI_UI.Resources.Behaviours
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
                var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

                var message = failures.Where(f => f.ErrorCode == "IdInRouteNotValidValidator")  // check for this to return 404 NotFound()
                    .Select(s => s.ErrorMessage).FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(message))
                    throw new IdInRouteNotValidException(message);

                if (failures.Count != 0)
                    throw new ValidationException(failures);
            }

            return await next();
        }
    }
}
