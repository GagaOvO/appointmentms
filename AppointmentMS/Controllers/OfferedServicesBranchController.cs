using System;
using AppointmentMS.Api.Web.Handlers.QueryHandlers;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.RequestValidators;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentMS.Api.Web.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferedServicesBranchController : ControllerBase
	{
        private readonly ISender _sender;

        public OfferedServicesBranchController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("{branchID}")]
        public async Task<ActionResult<List<ApiOfferedServicesBranch>>> GetStaffAppointmentsAsync(Guid branchID, CancellationToken cancellationToken)
        {
            return await _sender.Send(new OfferedServicesBranchQuery() { BranchID = branchID }, cancellationToken);
        }
    }
}

