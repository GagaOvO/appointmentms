using System;
using AppointmentMS.Api.Web.Handlers.CommandHandlers;
using AppointmentMS.Api.Web.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentMS.Api.Web.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController  : ControllerBase
	{
        private readonly ISender _sender;

        public AppointmentsController(ISender sender)
		{
            _sender = sender;
		}

        //[HttpGet]
        ////[Authorize(Policy = "RequireAdminRole")]
        //public async Task<ActionResult<bool>> BookAppointment(ApiUser user, CancellationToken cancellationToken)
        //{
        //    var request = await _sender.Send(new RegisterCommand() { User = user }, cancellationToken);
        //    if (!request.Item1)
        //    {
        //        return BadRequest(request.Item2);
        //    }
        //    return Ok(request.Item2);
        //}

        [HttpGet]
        [Authorize(Policy = "RequireAdminOrStaffLogin")]
        public async Task<ActionResult<bool>> GetAppointments(ApiUser user, CancellationToken cancellationToken)
        {
            var request = await _sender.Send(new GetAppointMentsCommand() { User = user }, cancellationToken);
            if (!request.Item1)
            {
                return BadRequest(request.Item2);
            }
            return Ok(request.Item2);
        }
    }
}

