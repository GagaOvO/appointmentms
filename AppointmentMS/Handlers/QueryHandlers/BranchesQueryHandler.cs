using System;
using AppointmentMS.Api.Web.Handlers.QueryHandlers;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.QueryHandlers
{
    public class BranchesQuery : IRequest<List<ApiBranch>>
    {
    }

    public class BranchesQueryHandler : IRequestHandler<BranchesQuery, List<ApiBranch>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public BranchesQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ApiBranch>> Handle(BranchesQuery request, CancellationToken cancellationToken)
        {
            var branches = (await _unitOfWork.BranchesRepository.GetAsync(null, null, cancellationToken))
                .ToList();

            return _mapper.Map<List<ApiBranch>>(branches);
        }
    }

}
    


