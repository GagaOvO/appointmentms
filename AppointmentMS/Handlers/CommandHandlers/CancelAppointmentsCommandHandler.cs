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
    public class CancelAppointmentsCommand : IRequest<ApiAppointment>
    {
        public ApiAppointment Appointment { get; set; }
    }

    public class CancelAppointmentsCommandHandler : IRequestHandler<CancelAppointmentsCommand, ApiAppointment>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CancelAppointmentsCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiAppointment> Handle(CancelAppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingAppointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.userID.ToString() == request.Appointment.userID.ToString(), null, cancellationToken)).SingleOrDefault();

            if (existingAppointment != null)
                existingAppointment.isCancelled = request.Appointment.isCancelled;

            if (request.Appointment.guestEmail != null)
            {
                var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                    urr.Email == request.Appointment.guestEmail, null, cancellationToken)).SingleOrDefault();

                if (existingguestUser == null)
                {
                    throw new ApiBadRequestException($"Cannot cancel appointment for non-existent guest user with email: {request.Appointment.guestEmail}");
                }

                var existingguestUserAppointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.userID.ToString() == existingguestUser.Id.ToString(), null, cancellationToken)).SingleOrDefault();

                if (existingguestUserAppointment == null)
                {
                    throw new ApiBadRequestException($"Cannot cancel non-existent appointment for guest user with email{request.Appointment.guestEmail}");
                }
                existingguestUserAppointment.isCancelled = request.Appointment.isCancelled;
            }

            await _unitOfWork.Save(cancellationToken);
            return _mapper.Map<ApiAppointment>(existingAppointment);
        }
    }
}

