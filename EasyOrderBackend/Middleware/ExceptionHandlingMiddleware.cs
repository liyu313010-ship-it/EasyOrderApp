using System.Text.Json;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Middleware
{
    public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;
        private readonly IHostEnvironment _env = env;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json; charset=utf-8";

                var errors = new List<string> { $"traceId:{context.TraceIdentifier}" };
                if (_env.IsDevelopment())
                {
                    errors.Add(ex.Message);
                }

                var payload = ApiResponseHelper.ErrorResponse<object?>("服务器内部错误", errors);
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}

