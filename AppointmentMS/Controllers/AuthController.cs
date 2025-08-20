using System.Security.Claims;
using AppointmentMS.Api.Web.Handlers.CommandHandlers;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.RequestValidators;
using AppointmentMS.DataAccess.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentMS.Api.Web.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly SignInManager<User> _signInManager;

        public AuthController(ISender sender, SignInManager<User> signInManager)
        {
            _sender = sender;
            _signInManager = signInManager;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiUser>> Register(ApiUser user, CancellationToken cancellationToken)
        {
            return await _sender.Send(new RegisterCommand() { User = user }, cancellationToken);
        }

        [HttpPost("register/admin")]
        [RolesFilter(new[] { "ADMIN" })]
        public async Task<ActionResult<ApiUser>> AdminRegisterUser(ApiUser user, string? roleName, CancellationToken cancellationToken)
        {
            return await _sender.Send(new RegisterCommand() { User = user , RoleName = roleName}, cancellationToken);
        }

        [HttpPost("login")]
        public async Task<LoginToken> Login(ApiLogin loginCredentials, CancellationToken cancellationToken)
        {
            return await _sender.Send(new LoginCommand() { LoginCredentials = loginCredentials }, cancellationToken);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task Logout(CancellationToken cancellationToken)
        {
            await _signInManager.SignOutAsync().ConfigureAwait(false);
        }
    }
}

