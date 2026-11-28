using ConversorDeMoedas.Api.Clients;
using ConversorDeMoedas.Api.Interfaces;
using ConversorDeMoedas.Api.Repository;
using ConversorDeMoedas.Api.Data;
using Microsoft.EntityFrameworkCore;
using ConversorDeMoedas.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder. Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IAwesomeApiClient, AwesomeApiClient>(c =>
{
    c.BaseAddress = new Uri("https://economia.awesomeapi.com.br/");
    // O HttpClient não envia User-Agent por padrão, e a AwesomeAPI pode responder 429
    // a requisições sem identificação. O navegador sempre envia um.
    c.DefaultRequestHeaders.UserAgent.ParseAdd("ConversorDeMoedas/1.0");
});

builder.Services.AddMemoryCache();
builder.Services.AddScoped<ICotacaoService, CotacaoService>();
builder.Services.AddScoped<ICotacaoRepository, CotacaoRepository>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();

app.MapControllers();
app.Run();