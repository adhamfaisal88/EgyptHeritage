using EgyptHeritage.Infrastructure.DependencyInjection;
using EgyptHeritage.Identity;
using MediatR;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Identity + JWT
builder.Services.AddIdentityServices(builder.Configuration);

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(EgyptHeritage.Application.Features.Places.Queries.GetAllPlaces.GetAllPlacesQuery).Assembly));

// Controllers
builder.Services.AddControllers();






var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
