using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Server.Common
{
    public class UserAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var token = context.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var userId = JwtHelper.GetUserIdFromToken(token);
            if (userId == null)
            {
                context.Result = new JsonResult(ApiResponse<string>.Fail("未授权或Token无效")) { StatusCode = 401 };
                return;
            }
            context.HttpContext.Items["UserId"] = userId.Value;
        }
    }
}
