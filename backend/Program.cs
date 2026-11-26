using ConversorDeMoedas.Api.Clients;
using ConversorDeMoedas.Api.Interfaces;
using ConversorDeMoedas.Api.Repository;
using ConversorDeMoedas.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder. Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IAwesomeApiClient, AwesomeApiClient>(c => c.BaseAddress = new Uri("https://economia.awesomeapi.com.br/"));

builder.Services.AddScoped<ICotacaoRepository, CotacaoRepository>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();
app.Run();