using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Acelab.Api.Services;
using Acelab.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                      .AddEnvironmentVariables();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<PgConnectionFactory>(sp =>
{
    var cs = builder.Configuration.GetConnectionString("Postgres")!;
    return new PgConnectionFactory(cs);
});

builder.Services.AddHttpClient<IntentClassifierService>(client =>
{
    var baseUrl = builder.Configuration.GetSection("Ollama")["BaseUrl"] ?? "http://localhost:11434";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddSingleton<ProductSearchService>();
builder.Services.AddSingleton<TelemetryStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
