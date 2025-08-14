using AppointmentMS.Api.Web.Handlers.CommandHandlers;
using AppointmentMS.Api.Web.Models;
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
        public async Task<ActionResult<ApiUser>> Register(ApiUser user, CancellationToken  cancellationToken)
        {
             return await _sender.Send(new RegisterCommand(){ User  = user}, cancellationToken);
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiUser>> Login(ApiUser user, CancellationToken cancellationToken)
        {
            return await _sender.Send(new LoginCommand() { User = user }, cancellationToken);
        }

        [HttpPost("logout")]
        public async Task Logout(CancellationToken cancellationToken)
        {
            await _signInManager.SignOutAsync().ConfigureAwait(false);
        }
    }
}

