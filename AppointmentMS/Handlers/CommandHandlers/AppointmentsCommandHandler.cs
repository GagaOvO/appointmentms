using System;
using System.Threading;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class AppointmentsCommand : IRequest<ApiAppointment>
    {
        public ApiAppointment Appointment { get; set; }
    }

    public class AppointmentsCommandHandler : IRequestHandler<AppointmentsCommand, ApiAppointment>
	{
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGetAppointmentsService _getAppointmentsService;

        public AppointmentsCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IGetAppointmentsService getAppointmentsService)
		{
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _getAppointmentsService = getAppointmentsService;
		}

        public async Task<ApiAppointment> Handle(AppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingUser = (await _unitOfWork.UsersRepository.GetAsync(urr => urr.Id == request.Appointment.userID.ToString(), null, cancellationToken)).SingleOrDefault();
            if(existingUser != null)
            {
                var existingAppointment = await _getAppointmentsService.GetAppointmentByDate(existingUser.Id, request.Appointment.dateTimeScheduled, cancellationToken);

                if (existingAppointment != null )
                {
                    throw new ApiBadRequestException($"Appointment for user: {existingUser.UserName} already exists for the same date");
                }
            }

            var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                urr.Email == request.Appointment.guestEmail, null, cancellationToken)).SingleOrDefault();

            if (existingguestUser != null)
            {
                var existingguestUserAppointment = await _getAppointmentsService.GetAppointmentByDate(existingguestUser.Id, request.Appointment.dateTimeScheduled, cancellationToken);

                if (existingguestUserAppointment != null)
                {
                    throw new ApiBadRequestException($"Appointment for guest user: {existingUser.UserName} already exists for the same date");
                }
            }

            request.Appointment.dateTimeScheduled = DateTime.UtcNow;
            request.Appointment.isCancelled = false;
            await _unitOfWork.AppointmentsRepository.Insert(_mapper.Map<Appointment>(request.Appointment), cancellationToken);
            await _unitOfWork.Save();

            return request.Appointment;
        }
    }
}

