using Exemplo;
using Microsoft.EntityFrameworkCore;
using MovimentacoesBancarias;
using Pagamentos;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5090");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ServMovimentos>();
builder.Services.AddScoped<IServPagamento, ServPagamento>();
builder.Services.AddHttpClient<ContasClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Microservices:Contas:BaseUrl"] ?? "http://localhost:5089");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();
    dataContext.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
