using System;
using AppointmentMS.Api.Web.Handlers.CommandHandlers;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Models.Enums;
using AppointmentMS.Api.Web.RequestValidators;
using AppointmentMS.DataAccess.Models;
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

        [HttpPost("book/guest")]
        public async Task<ActionResult<ApiAppointment>> BookAppointmentAsGuestAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new AppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }

        [HttpPost("book")]
        [Authorize]
        public async Task<ActionResult<ApiAppointment>> BookAppointmentAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new AppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }

        [HttpPut("reschedule")]
        [Authorize]
        public async Task<ActionResult<ApiAppointment>> RescheduleAppointmentAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new RescheduleAppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }

        [HttpPut("reschedule/guest")]
        public async Task<ActionResult<ApiAppointment>> RescheduleGuestAppointmentAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new RescheduleAppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }

        [HttpPut("cancel")]
        [Authorize]
        public async Task<ActionResult<ApiAppointment>> CancelAppointmentAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new CancelAppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }

        [HttpPut("cancel/guest")]
        public async Task<ActionResult<ApiAppointment>> CancelGuestAppointmentAsync(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            return await _sender.Send(new CancelAppointmentsCommand() { Appointment = appointment }, cancellationToken);
        }
    }
}

