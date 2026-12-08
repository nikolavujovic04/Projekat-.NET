using Application.Artikli.Commands;
using FluentValidation;
using Infrastructure;
using RestWebApi.ErrorHandling;
using System.Diagnostics;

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

// Merenje vremena obrade svakog zahteva (kao na vezbama)
app.Use(async (context, next) => {
    Console.WriteLine($"Pristigao je zahtev: {context.Request.Method} {context.Request.Path}");
    Stopwatch s = Stopwatch.StartNew();
    await next();
    Console.WriteLine($"Zahtev je obradjen za: {s.ElapsedMilliseconds}");
});

app.UseAuthorization();

app.MapControllers();

app.Run();
