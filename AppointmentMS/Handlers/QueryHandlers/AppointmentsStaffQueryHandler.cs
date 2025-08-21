using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.QueryHandlers
{
    public class AppointmentsStaffQuery : IRequest<List<ApiAppointment>>
    {
        public StaffAppointment StaffAppointment { get; set; }
     }

    public class AppointmentsStaffQueryHandler : IRequestHandler<AppointmentsStaffQuery, List<ApiAppointment>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentsStaffQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ApiAppointment>> Handle(AppointmentsStaffQuery request, CancellationToken cancellationToken)
        {
            var appointments = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                app.UserID == request.StaffAppointment.UserID , null, cancellationToken)).ToList();

            return _mapper.Map<List<ApiAppointment>>(appointments);
        }
    }
}

