using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class LoginCommand : IRequest<(bool, string)>
    {
        public ApiUser User { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, (bool, string)>
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;

        public LoginCommandHandler(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<(bool, string)> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.User.Email);
            if (user == null)
            {
                return (false, "Invalid credentials");
            }
            var result = await _signInManager.CheckPasswordSignInAsync(
                user, user.PasswordHash, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return (true, String.Empty);
            }

            return (false, "Invalid credentials");
        }
    }
}

