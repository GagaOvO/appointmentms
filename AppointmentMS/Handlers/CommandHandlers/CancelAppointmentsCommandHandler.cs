using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class CancelAppointmentsCommand : IRequest<ApiAppointment>
    {
        public ApiAppointment Appointment { get; set; }
    }

    public class CancelAppointmentsCommandHandler : IRequestHandler<CancelAppointmentsCommand, ApiAppointment>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGetAppointmentsService _getAppointmentsService;

        public CancelAppointmentsCommandHandler(IUnitOfWork unitOfWork, IGetAppointmentsService getAppointmentsService)
        {
            _unitOfWork = unitOfWork;
            _getAppointmentsService = getAppointmentsService;
        }

        public async Task<ApiAppointment> Handle(CancelAppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingAppointment = await _getAppointmentsService.GetAppointment(request.Appointment.userID.ToString(), cancellationToken);

            if (existingAppointment == null)
            {
                throw new ApiBadRequestException($"Appointment not found");
            }

            existingAppointment.isCancelled = request.Appointment.isCancelled;

            if (request.Appointment.guestEmail != null)
            {
                var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                    urr.Email == request.Appointment.guestEmail, null, cancellationToken)).SingleOrDefault();

                if (existingguestUser == null)
                {
                    throw new ApiBadRequestException($"Guest User not found");
                }

                var existingguestUserAppointment = await _getAppointmentsService.GetAppointment(existingguestUser.Id, cancellationToken);
                if (existingguestUserAppointment == null)
                {
                    throw new ApiBadRequestException($"Guest Appointment not found");
                }
                existingguestUserAppointment.isCancelled = request.Appointment.isCancelled;
            }

            await _unitOfWork.Save(cancellationToken);
            return request.Appointment;
        }
    }
}

