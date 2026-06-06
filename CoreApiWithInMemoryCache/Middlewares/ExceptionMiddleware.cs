using System.Net;
using System.Text.Json;

namespace CoreApiWithInMemoryCache.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly object _fileLock = new(); // Prevents multi-thread writing conflicts
        private readonly ILogger<ExceptionMiddleware> _logger;
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                try
                {
                    _logger.LogError(ex, ex.Message);
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        StatusCode = context.Response.StatusCode,
                        Message = ex.Message
                    });
                }
                catch (Exception exe)
                {

                }


                // 2. Return safe response to client
                //  await HandleExceptionAsync(context, ex);
            }
        }


        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var errorPayload = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "A system error occurred. Please check the local log files for tracking IDs."
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(errorPayload));
        }
    }
}
