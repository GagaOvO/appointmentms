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
        private readonly IMapper _mapper;

        public RescheduleAppointmentsCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiAppointment> Handle(RescheduleAppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingAppointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.userID.ToString() == request.Appointment.userID.ToString(), null, cancellationToken)).SingleOrDefault();

            if (existingAppointment != null)
                existingAppointment.dateTimeScheduled = request.Appointment.dateTimeScheduled;

            if (request.Appointment.guestEmail != null)
            {
                var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                    urr.Email == request.Appointment.guestEmail, null, cancellationToken)).SingleOrDefault();

                if (existingguestUser ==  null)
                {
                    throw new ApiBadRequestException($"Cannot re-schedule appointment for non-existent guest user with emaul {request.Appointment.guestEmail}");
                }

                var existingguestUserAppointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.userID.ToString() == existingguestUser.Id, null, cancellationToken)).SingleOrDefault();


                if (existingguestUserAppointment == null)
                {
                    throw new ApiBadRequestException($"Cannot re-schedule non-existent appointment for guest user with email{request.Appointment.guestEmail}");
                }

                existingguestUserAppointment.dateTimeScheduled = request.Appointment.dateTimeScheduled;
            }

            await _unitOfWork.Save(cancellationToken);
            return _mapper.Map<ApiAppointment>(existingAppointment);
        }
    }
}

