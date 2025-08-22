using System.Threading;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Services;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;
using Org.BouncyCastle.Asn1.Ocsp;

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
        private readonly IEmailSenderService _emailSenderService;
        private readonly ISender _sender;

        public AppointmentsCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IGetAppointmentsService getAppointmentsService, IEmailSenderService emailSenderService, ISender sender)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _getAppointmentsService = getAppointmentsService;
            _emailSenderService = emailSenderService;
            _sender = sender;
        }

        public async Task<ApiAppointment> Handle(AppointmentsCommand request, CancellationToken cancellationToken)
        {
            var existingUser = (await _unitOfWork.UsersRepository.GetAsync(urr => urr.Id == request.Appointment.UserID, null, cancellationToken)).SingleOrDefault();
            if (existingUser != null)
            {
                var existingAppointment = await _getAppointmentsService.GetAppointmentByDate(existingUser.Id, request.Appointment.DateTimeScheduled, cancellationToken);

                if (existingAppointment != null)
                {
                    throw new ApiBadRequestException($"Appointment for user: {existingUser.UserName} already exists for the same date");
                }
            }

            var userRole = (await _unitOfWork.UserRolesRepository.GetAsync(urr => urr.UserId == request.Appointment.UserID, null, cancellationToken, "Role")).SingleOrDefault();
            if (request.Appointment.GuestEmail != null  && (userRole != null && userRole.Role.Name == "GUEST"))
            {
                var guestUserId  = await HandleGuestUserAppointment(request.Appointment, cancellationToken);
                request.Appointment.UserID = guestUserId;
            }

            request.Appointment.ID = Guid.NewGuid();
            request.Appointment.isCancelled = false;
            await _unitOfWork.AppointmentsRepository.Insert(_mapper.Map<Appointment>(request.Appointment), cancellationToken);
            await _unitOfWork.Save();

            await _emailSenderService.SendAppoinmentBookingConfirmation(request.Appointment, cancellationToken);

            return request.Appointment;
        }

        private async Task<Guid> HandleGuestUserAppointment(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            var existingguestUser = (await _unitOfWork.UsersRepository.GetAsync(urr =>
                    urr.Email == appointment.GuestEmail, null, cancellationToken)).SingleOrDefault();

            if (existingguestUser != null)
            {
                var existingguestUserAppointment = await _getAppointmentsService.GetAppointmentByDate(existingguestUser.Id, appointment.DateTimeScheduled, cancellationToken);

                if (existingguestUserAppointment != null)
                {
                    throw new ApiBadRequestException($"Appointment for guest user: {existingguestUser.UserName} already exists for the same date");
                }
            }

            if(existingguestUser == null)
            {
                var newUser = new RegisterCommand
                {
                    User = new ApiUser
                    {
                        Id = Guid.NewGuid(),
                        UserName = appointment.GuestName,
                        Email = appointment.GuestEmail,
                        Password = "GuestPassword1!"
                    }
                };

                await _sender.Send(newUser, cancellationToken);
                return newUser.User.Id;
            }

            return existingguestUser.Id;
        }
    }
}

