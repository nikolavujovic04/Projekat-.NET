using Application.Artikli.Commands;
using FluentValidation;
using Infrastructure;
using RestWebApi.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MagacinContext>();

builder.Services.AddValidatorsFromAssemblyContaining<AzurirajStanjeCommandValidator>();

builder.Services.AddMediatR(conf => {
    conf.RegisterServicesFromAssemblyContaining<AzurirajStanjeCommand>();
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
