using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Server.Common;

namespace Server.Middleware
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(e => e.Value.Errors.Count > 0)
                    .Select(e => new
                    {
                        Field = e.Key,
                        Error = e.Value.Errors.First().ErrorMessage
                    }).ToList();
                var message = string.Join("; ", errors.Select(e => $"{e.Field}: {e.Error}"));
                var result = ApiResponse<object>.Fail(message, 400);
                context.Result = new BadRequestObjectResult(result);
                return;
            }

            // 执行后续操作
            var resultContext = await next();

            // 如果结果已经是 IActionResult，不需要额外处理
            if (resultContext.Result is IActionResult)
                return;

            // 如果结果不是 ApiResponse，包装成 ApiResponse
            if (resultContext.Result is ObjectResult objectResult &&
                objectResult.Value != null &&
                !objectResult.Value.GetType().IsGenericType &&
                objectResult.Value.GetType().GetGenericTypeDefinition() != typeof(ApiResponse<>))
            {
                resultContext.Result = new ObjectResult(ApiResponse<object>.Success(objectResult.Value));
            }
        }
    }
}
