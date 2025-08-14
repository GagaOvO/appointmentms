using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Models;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class LoginCommand : IRequest<ApiUser>
    {
        public ApiUser User { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiUser>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IMapper _mapper;

        public LoginCommandHandler(UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
        }

        public async Task<ApiUser> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.User.Email);
            if (user == null)
            {
                throw new Exception($"Login Attempt unsucccessful. User not found");
            }
            var result = await _signInManager.CheckPasswordSignInAsync(
                user, user.PasswordHash, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return _mapper.Map<ApiUser>(user);
            }

            throw new Exception($"Login Attempt unsucccessful. Invalid credentials");
        }
    }
}

