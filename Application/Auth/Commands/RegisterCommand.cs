using Application.Exceptions;
using Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands
{
    // Novog magacionera registruje admin (endpoint je zakljucan na rolu Admin)
    public class RegisterCommand : IRequest<string>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
    }

    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Korisnicko ime je obavezno");
            // Identity podrazumevano trazi najmanje 6 karaktera
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Lozinka je obavezna")
                .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 karaktera");
            RuleFor(x => x.Ime).NotEmpty().WithMessage("Ime je obavezno");
            RuleFor(x => x.Prezime).NotEmpty().WithMessage("Prezime je obavezno");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan")
                .EmailAddress().WithMessage("Email nije ispravan");
        }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
    {
        private readonly UserManager<Magacioner> userManager;
        private readonly IValidator<RegisterCommand> validator;

        public RegisterCommandHandler(UserManager<Magacioner> userManager, IValidator<RegisterCommand> validator)
        {
            this.userManager = userManager;
            this.validator = validator;
        }

        public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            // Korisnicko ime je jedinstveno, pa proveravamo pre upisa (kao kod kategorije)
            if (await userManager.FindByNameAsync(request.Username) != null)
            {
                throw new RegistracijaException($"Korisnik sa imenom {request.Username} vec postoji!");
            }

            Magacioner korisnik = new Magacioner()
            {
                UserName = request.Username,
                Email = request.Email,
                Ime = request.Ime,
                Prezime = request.Prezime
            };

            // CreateAsync hesira lozinku i proverava pravila Identity-ja (isto kao u Program.cs)
            var result = await userManager.CreateAsync(korisnik, request.Password);
            if (!result.Succeeded)
            {
                throw new RegistracijaException(string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            // Svaki novi korisnik je magacioner; admin se ne registruje preko API-ja
            await userManager.AddToRoleAsync(korisnik, "Magacioner");

            return korisnik.Id;
        }
    }
}
