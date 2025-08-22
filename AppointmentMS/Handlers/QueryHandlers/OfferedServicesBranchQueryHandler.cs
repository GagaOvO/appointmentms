using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.QueryHandlers
{
    public class OfferedServicesBranchQuery : IRequest<List<ApiOfferedServicesBranch>>
    {
        public Guid BranchID { get; set; }
    }

    public class OfferedServicesBranchQueryHandler : IRequestHandler<OfferedServicesBranchQuery, List<ApiOfferedServicesBranch>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public OfferedServicesBranchQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ApiOfferedServicesBranch>> Handle(OfferedServicesBranchQuery request, CancellationToken cancellationToken)
        {
            var offeredServices = (await _unitOfWork.OfferedServicesBranchRepository.GetAsync(app =>
                app.BranchID == request.BranchID, null, cancellationToken, "Branch", "Service"))
                .ToList();

            return _mapper.Map<List<ApiOfferedServicesBranch>>(offeredServices);
        }
    }
}

