using Microsoft.AspNetCore.Mvc;
using web_api.Controllers;

var builder = WebApplication.CreateBuilder(args);

// 1. 移除重复的 AddControllers（原代码写了两次，冗余）
builder.Services.AddControllers();

// 2. 配置 Swagger（保持不变，开发环境用）
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. 修复 CORS 配置：开发环境允许所有来源（方便外网测试），生产环境需指定具体域名
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // 开发环境：允许所有前端地址访问（解决外网前端跨域）
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            // 生产环境：替换为你的实际前端公网地址（如 "https://your-frontend.com"）
            policy.WithOrigins("https://your-frontend.com")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

var app = builder.Build();

// 4. 中间件顺序：UseCors 必须在 UseAuthorization 之前、MapControllers 之前（关键！）
app.UseCors("AllowAllOrigins");

// 5. 开发环境启用 Swagger（保持不变）
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 6. 授权中间件（保持不变）
app.UseAuthorization();

// 7. 路由映射（保持不变）
app.MapGet("/api/run", () =>
{
    return $"执行成功 当前时间:{DateTime.Now}";
});

app.MapPost("/api/test6666", ([FromForm] string username, [FromForm] string password) =>
{
    return $"执行注册成功{username} 当前时间:{DateTime.Now}";
});

// 控制器路由映射（保持不变）
app.MapControllers();

// 8. 修复监听地址：从 localhost:5000 改为 0.0.0.0:5000（允许所有网络接口访问）
app.Run("http://0.0.0.0:5000");