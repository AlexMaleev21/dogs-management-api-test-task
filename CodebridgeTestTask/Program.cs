using CodebridgeTestTask.Configuration;
using CodebridgeTestTask.Middleware;
using CodebridgeTestTask.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCore(builder.Configuration);
builder.Services.AddLogging();
builder.Services.AddHttpLogging(options => { });

builder.Services.Configure<RateLimitingConfiguration>(
    builder.Configuration.GetSection("RateLimiting"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("v1/swagger.json", "Codebridge Test Task API V1");
        c.OAuthAppName("Codebridge Test Task API");
    });
}

app.UseMiddleware<JSONSyntaxValidationMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();
app.UseHttpLogging();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();