using Application.Exceptions;
using Domain;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands
{
    public class LoginCommand : IRequest<string>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly UserManager<Magacioner> userManager;
        private readonly IJwtService jwtService;

        public LoginCommandHandler(UserManager<Magacioner> userManager, IJwtService jwtService)
        {
            this.userManager = userManager;
            this.jwtService = jwtService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByNameAsync(request.Username);
            if (user == null)
            {
                throw new AuthException();
            }

            // Lozinka se u bazi cuva kao hes, pa je proverava UserManager
            var res = await userManager.CheckPasswordAsync(user, request.Password);
            if (res == false)
            {
                throw new AuthException();
            }

            var userRoles = await userManager.GetRolesAsync(user);

            return jwtService.GenerateToken(user.UserName, userRoles[0]);
        }
    }
}
