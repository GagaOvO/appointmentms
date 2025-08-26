using System;
using AppointmentMS.Api.Web.Handlers.QueryHandlers;
using AppointmentMS.Api.Web.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentMS.Api.Web.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
	{
        private readonly ISender _sender;

        public BranchController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet()]
        public async Task<ActionResult<List<ApiBranch>>> GetBranchesAsync(CancellationToken cancellationToken)
        {
            return await _sender.Send(new BranchesQuery() { }, cancellationToken);
        }
    }
}

