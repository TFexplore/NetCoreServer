using Microsoft.AspNetCore.Http;
using System.Net;
using System.Threading.Tasks;
using System.Text.Json;
using Server.Common;


namespace Server.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Logger.log(ex, "GlobalExceptionMiddleware");
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var response = ApiResponse<string>.Fail("服务器内部错误");
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
