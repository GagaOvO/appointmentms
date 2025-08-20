using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class RescheduleAppointmentsCommand : IRequest<ApiAppointment>
    {
        public ApiAppointment Appointment { get; set; }
    }

    public class RescheduleAppointmentsCommandHandler : IRequestHandler<RescheduleAppointmentsCommand, ApiAppointment>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGetAppointmentsService _getAppointmentsService;
        private readonly IMapper _mapper;

        public RescheduleAppointmentsCommandHandler(IUnitOfWork unitOfWork, IGetAppointmentsService getAppointmentsService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _getAppointmentsService = getAppointmentsService;
            _mapper = mapper;
        }

        public async Task<ApiAppointment> Handle(RescheduleAppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingAppointment = await _getAppointmentsService.GetAppointment(request.Appointment.userID.ToString(), cancellationToken);

            if (existingAppointment != null)
                existingAppointment.isCancelled = true;
                existingAppointment.dateTimeScheduled = request.Appointment.dateTimeScheduled;

            if (request.Appointment.guestEmail != null)
            {
                var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                    urr.Email == request.Appointment.guestEmail, null, cancellationToken)).SingleOrDefault();

                if (existingguestUser ==  null)
                {
                    throw new ApiBadRequestException($"Guest User not found");
                }

                var existingguestUserAppointment = await _getAppointmentsService.GetAppointment(existingguestUser.Id, cancellationToken);
                existingguestUserAppointment.dateTimeScheduled = request.Appointment.dateTimeScheduled;
            }

            await _unitOfWork.Save(cancellationToken);
            return _mapper.Map<ApiAppointment>(existingAppointment);
        }
    }
}

