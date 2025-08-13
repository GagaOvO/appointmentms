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
        private readonly SignInManager<Users> _signInManager;

        public AuthController(ISender sender, SignInManager<Users> signInManager)
		{
            _sender = sender;
            _signInManager = signInManager;
        }

        [HttpPost("register")]
        public async Task<ActionResult<bool>> Register(ApiUser user, CancellationToken  cancellationToken)
        {
            var request = await _sender.Send(new RegisterCommand(){ User  = user}, cancellationToken);
            if(!request.Item1)
            {
                return BadRequest(request.Item2);
            }
            return Ok(request.Item2);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(ApiUser user, CancellationToken cancellationToken)
        {
            var request = await _sender.Send(new LoginCommand() { User = user }, cancellationToken);
            if (!request.Item1)
            {
                return BadRequest(request.Item2);
            }
            return Ok(request.Item2);
        }

        [HttpPost("logout")]
        public async Task Logout(CancellationToken cancellationToken)
        {
            await _signInManager.SignOutAsync().ConfigureAwait(false);
        }
    }
}

