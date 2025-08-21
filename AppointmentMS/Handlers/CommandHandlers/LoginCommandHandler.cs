using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Models;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class LoginCommand : IRequest<LoginToken>
    {
        public ApiLogin LoginCredentials { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginToken>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IOptions<APMSSettings> _appSettings;

        public LoginCommandHandler(UserManager<User> userManager, SignInManager<User> signInManager, IOptions<APMSSettings> appSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _appSettings = appSettings;
        }

        public async Task<LoginToken> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.LoginCredentials.Email);
            if (user == null)
            {
                throw new Exception($"Login Attempt unsucccessful. User not found");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(
                user, request.LoginCredentials.Password, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var response = GenerateJwtToken(user.Id.ToString());
                return new LoginToken { Token = response };
            }

            throw new Exception($"Login Attempt unsucccessful. Invalid credentials");
        }

        private string GenerateJwtToken(string userId)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.Value.JWTSecret!));

            var claims = new List<Claim>
            {
                new ("UserId", userId )
            };

            var creds = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(30),
                SigningCredentials  = creds,
                Issuer  = _appSettings.Value.Issuer,
                Audience = _appSettings.Value.Audience
            };

            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken= tokenHandler.WriteToken(securityToken);
            return jwtToken;
        }
    }
}