using CodebridgeTestTask.Configuration;
using Microsoft.Extensions.Options;

namespace CodebridgeTestTask.Middleware
{
    public class RateLimitingMiddleware
    {
        //config parameters are in appsetings
        private readonly RateLimitingConfiguration _config;
        private readonly RequestDelegate _next;
        private static readonly Dictionary<string, Queue<DateTime>> _requestLogs = new Dictionary<string, Queue<DateTime>>();
        private readonly object _lockObject = new object();

        public RateLimitingMiddleware(RequestDelegate next, IOptions<RateLimitingConfiguration> config)
        {
            _next = next;
            _config = config.Value;
        }

        public string GetClientIp(HttpContext context)
        {
            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown IP";
        }

        /*Maintains a queue of requests, removes outdated ones (which are older than config time window).
          Returns true or false if there are more or less requests than config max requests parameter*/
        public bool IsRateLimited(string clientIp)
        {
            if (!_config.IsEnabled)
            {
                return false;
            }
            lock (_lockObject)
            {
                var now = DateTime.UtcNow;
                var windowStart = now.AddSeconds(-_config.TimeWindowSeconds);
                if (!_requestLogs.ContainsKey(clientIp))
                {
                    _requestLogs[clientIp] = new Queue<DateTime>();
                }

                var requests = _requestLogs[clientIp];

                while (requests.Count > 0 && requests.Peek() < windowStart)
                {
                    requests.Dequeue();
                }

                if(requests.Count >= _config.MaxRequests)
                {
                    return true;
                }

                requests.Enqueue(now);
                return false;
            }
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var clientIp = GetClientIp(context);

            if (IsRateLimited(clientIp))
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Too many requests. Try again later.");
                return;
            }

            await _next(context);
        }

        public void ClearLogsForTesting()
        {
            _requestLogs.Clear();
        }


    }
}
