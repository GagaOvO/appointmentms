using System;
using AppointmentMS.Api.Web.Handlers.CommandHandlers;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Models.Enums;
using AppointmentMS.Api.Web.RequestValidators;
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
        private readonly  string[] _adminAppointmentRoleNames = new string[] { UserRoles.ADMIN.ToString(), UserRoles.STAFF.ToString() };

        public AppointmentsController(ISender sender)
		{
            _sender = sender;
		}

        [HttpGet("admin")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(List<ApiAppointment>), StatusCodes.Status200OK)]
        //[RolesFilter(new string[] {  "ADMIN", "STAFF"})]
        public async Task<ActionResult<bool>> GetAppointmentsPermittedUsersAsync(CancellationToken cancellationToken)
        {
            //var request = await _sender.Send(new GetAppointMentsCommand() { User = user }, cancellationToken);
            //if (!request.Item1)
            //{
            //    return BadRequest(request.Item2);
            //}
            //return Ok(request.Item2);
            return true;
        }
    }
}

