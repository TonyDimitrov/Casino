using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using IdentityService.Features.Auth;
using IdentityService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// CQRS services
builder.Services.AddSingleton<IUserStore, InMemoryUserStore>();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<CommandDispatcher>();

// Register handlers
builder.Services.AddTransient<ICommandHandler<RegisterCommand, bool>, RegisterCommandHandler>();
builder.Services.AddTransient<ICommandHandler<LoginCommand, AuthResult?>, LoginCommandHandler>();
builder.Services.AddTransient<ICommandHandler<RefreshCommand, AuthResult?>, RefreshCommandHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
