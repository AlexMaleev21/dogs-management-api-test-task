using System.Text.Json;

namespace CodebridgeTestTask.Middleware
{
    public class JSONSyntaxValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<JSONSyntaxValidationMiddleware> _logger;

        public JSONSyntaxValidationMiddleware(RequestDelegate next, ILogger<JSONSyntaxValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /*Gets content body from post method with JSON content type and tries to parse it.
          Writes custom response if JSON is invalid*/
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method is "POST" && context.Request.ContentType?.StartsWith("application/json") == true)
            {
                context.Request.EnableBuffering();

                using var render = new StreamReader(
                    context.Request.Body
                    );

                var body = await render.ReadToEndAsync();

                context.Request.Body.Position = 0;

                try
                {
                    using var jsonDocument = JsonDocument.Parse(body);
                    await _next(context);
                }
                catch(JsonException ex)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    var errorResponse = new
                    {
                        Message = "Request body contains invalid JSON"
                    };

                    var jsonResponse = JsonSerializer.Serialize(errorResponse);

                    await context.Response.WriteAsync(jsonResponse);
                    return;
                }
            }
            else
            {
                await _next(context);
            }
        }
    }
}
