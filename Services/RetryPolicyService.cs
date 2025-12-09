using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace CampusTicketSystem.Services
{
    public class RetryPolicyService
    {
        private readonly ILogger<RetryPolicyService> _logger;

        public RetryPolicyService(ILogger<RetryPolicyService> logger)
        {
            _logger = logger;
        }

        public AsyncRetryPolicy GetRetryPolicy(int maxRetries = 3, int delaySeconds = 2)
        {
            return Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(
                    retryCount: maxRetries,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt) * delaySeconds),
                    onRetry: (exception, timeSpan, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            "Retry {RetryCount} after {Delay}ms due to: {Exception}",
                            retryCount,
                            timeSpan.TotalMilliseconds,
                            exception.Message);
                    });
        }

        public async Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> operation,
            int maxRetries = 3,
            int delaySeconds = 2,
            T? fallbackValue = default)
        {
            var policy = GetRetryPolicy(maxRetries, delaySeconds);

            try
            {
                return await policy.ExecuteAsync(operation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "All retry attempts failed, using fallback value");
                return fallbackValue ?? default(T)!;
            }
        }
    }
}

