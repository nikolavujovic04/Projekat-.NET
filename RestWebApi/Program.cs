using Application.Artikli.Commands;
using Domain;
using FluentValidation;
using Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using RestWebApi.ErrorHandling;
using System.Diagnostics;
using System.Text;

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

builder.Services.AddScoped<IJwtService, JwtTokenService>();

// Identity: korisnici (Magacioner) i role se cuvaju u nasoj bazi preko MagacinContext-a
builder.Services.AddIdentityCore<Magacioner>(c =>
{
    c.Password.RequireDigit = false;
    c.Password.RequireNonAlphanumeric = false;
    c.Password.RequireUppercase = false;
}).AddRoles<IdentityRole>()
.AddEntityFrameworkStores<MagacinContext>();

// JWT: svaki zahtev sa tokenom se proverava istim kljucem kojim je token potpisan (JwtTokenService)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ovojetajnikljuczamagacin1234567890123"))
        };
    });

var app = builder.Build();

// Pocetni korisnici i role (samo ako u bazi jos nema korisnika)
var scope = app.Services.CreateScope();

var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Magacioner>>();
var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

if (!userManager.Users.Any())
{
    IdentityRole rolaAdmin = new() { Name = "Admin" };
    IdentityRole rolaMagacioner = new() { Name = "Magacioner" };

    await roleManager.CreateAsync(rolaAdmin);
    await roleManager.CreateAsync(rolaMagacioner);

    Magacioner admin = new Magacioner()
    {
        Ime = "Pera",
        Prezime = "Peric",
        Email = "admin@magacin.com",
        UserName = "admin"
    };
    await userManager.CreateAsync(admin, "admin123");
    await userManager.AddToRoleAsync(admin, "Admin");

    Magacioner magacioner = new Magacioner()
    {
        Ime = "Marko",
        Prezime = "Markovic",
        Email = "marko@magacin.com",
        UserName = "marko"
    };
    await userManager.CreateAsync(magacioner, "marko123");
    await userManager.AddToRoleAsync(magacioner, "Magacioner");
}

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
