using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.QueryHandlers
{
    public class AppointmentsQuery : IRequest<List<ApiAppointment>>
    {
        public int Skip { get; set; }
        public int Take { get; set; }
    }

    public class AppointmentsQueryHandler : IRequestHandler<AppointmentsQuery, List<ApiAppointment>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentsQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ApiAppointment>> Handle(AppointmentsQuery request, CancellationToken cancellationToken)
        {
            var appointments = (await _unitOfWork.AppointmentsRepository.GetAsync(null, null, cancellationToken))
                .Skip(request.Skip)
                .Take(request.Take)
                .ToList();

            return _mapper.Map<List<ApiAppointment>>(appointments);
        }
    }
}

