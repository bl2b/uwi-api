using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Behaviours
{
    public class PerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly Stopwatch _timer;
        private readonly ILogger<TRequest> _logger;

        public PerformanceBehaviour(ILogger<TRequest> logger)
        {
            _timer = new Stopwatch();

            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            // request
            _logger.LogInformation("Handling request: {Name} {@Request}", typeof(TRequest).Name, request);

            _timer.Start();

            var response = await next();

            _timer.Stop();

            var elapsedMilliseconds = _timer.ElapsedMilliseconds;

            if (elapsedMilliseconds > 500)
            {
                // response
                _logger.LogWarning("    Handling respons: {Name} ({ElapsedMilliseconds} ms) {@Respons}", typeof(TResponse).Name, elapsedMilliseconds, response);
            }
            else
            {
                // response
                _logger.LogInformation("Handling respons: {Name} ({ElapsedMilliseconds} ms) {@Respons}", typeof(TResponse).Name, elapsedMilliseconds, response);
            }

            return response;
        }
    }
}
