using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ExoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ExoConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<ProjetoRepository>();

var app = builder.Build();

app.UseRouting();
app.MapControllers();

app.Run();
