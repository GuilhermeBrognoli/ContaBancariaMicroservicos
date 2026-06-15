using Microsoft.OpenApi.Models;
using NotificacaoService.Integrations;
using NotificacaoService.Interfaces;
using NotificacaoService.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5005");

// ─── Serilog ─────────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/notificacao-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ─── Controllers ──────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ─── Swagger ─────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NotificacaoService API",
        Version = "v1",
        Description = "Microservice responsável pelo envio de notificações para os demais serviços bancários."
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

// ─── Serviços de Notificação ─────────────────────────────────────────────────
builder.Services.AddSingleton<INotificacaoRepository, NotificacaoInMemoryRepository>();
builder.Services.AddScoped<INotificacaoService, NotificacaoAppService>();

// ─── HTTP Client (para outros microservices chamarem este) ────────────────────
builder.Services.AddHttpClient<NotificacaoHttpClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Microservices:Notificacao:BaseUrl"] ?? "http://localhost:5005");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// ─── CORS (ajuste conforme seu ambiente) ─────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// ─── Pipeline ─────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NotificacaoService v1"));
}

app.UseSerilogRequestLogging();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
