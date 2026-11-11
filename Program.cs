var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS：白名单方式，来源从 appsettings.json 的 Cors:Origins 读取。
// 不要使用 AllowAnyOrigin（尤其不要与 AllowCredentials 同时使用）。
var allowedOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                     ?? new[] { "http://localhost:5500", "http://localhost:8080" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowedOrigins");
app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/run", () => $"ok {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

// 监听所有网卡便于局域网/服务器部署；生产环境建议前置反向代理并启用 HTTPS
app.Run("http://0.0.0.0:5000");
