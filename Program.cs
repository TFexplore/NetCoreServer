using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Server.Common;
using Server.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//自动校验错误统一返回
builder.Services.AddControllers(option =>
{
    option.Filters.Add<ValidationFilter>();
});
builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.SuppressModelStateInvalidFilter = true;
});
// 数据库初始化：扫描 Model 下所有实体并建表
var modelAssembly = Assembly.GetExecutingAssembly();
var modelTypes = modelAssembly.GetTypes()
    .Where(t => t.Namespace != null && t.Namespace.StartsWith("Server.Model") && t.IsClass && t.IsPublic)
    .ToArray();
DbManager.Instance.Client.CodeFirst.InitTables(modelTypes);


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
// 添加全局异常处理中间件
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
