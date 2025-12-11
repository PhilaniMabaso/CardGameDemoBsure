
using CardGame.Infrastructure;
using CardGame.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CardGameDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

builder.Services.AddScoped<GameDealer>();
builder.Services.AddScoped<IGameRepository, GameRepository>();

builder.Services.AddControllers();

builder.Services.AddCors(options => {
    options.AddPolicy("SpaDev", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("SpaDev");
app.MapControllers();

app.Run();
