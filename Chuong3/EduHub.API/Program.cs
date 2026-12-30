
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Repositories;
using EduHub.Application.Clubs.Commands;
using EduHub.Application.Clubs.Queries;

var builder = WebApplication.CreateBuilder(args);

// Dang ky Controller
builder.Services.AddControllers();

// Dang ky Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "EduHub API",
        Version = "v1"
    });
});

// Dang ky Repository
builder.Services.AddScoped<
    IClubRepository,
    InMemoryClubRepository>();

// Dang ky Handler
builder.Services.AddScoped<GetClubsQueryHandler>();
builder.Services.AddScoped<GetClubByIdQueryHandler>();
builder.Services.AddScoped<CreateClubCommandHandler>();
builder.Services.AddScoped<DeleteClubCommandHandler>();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
