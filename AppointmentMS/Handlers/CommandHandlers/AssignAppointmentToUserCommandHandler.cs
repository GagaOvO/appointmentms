using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class AssignAppointmentToUserCommand : IRequest<ApiAppointment>
    {
        public AssignUserToAppointment Assignment { get; set; }
    }

    public class AssignAppointmentToUserCommandHandler : IRequestHandler<AssignAppointmentToUserCommand, ApiAppointment>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssignAppointmentToUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiAppointment> Handle(AssignAppointmentToUserCommand request, CancellationToken cancellationToken)
        {
            var user = (await _unitOfWork.UsersRepository.GetAsync(usr =>
                        usr.Id == request.Assignment.UserID, null, cancellationToken)).SingleOrDefault();

            if (user == null)
            {
                throw new ApiBadRequestException($"Cannot assignn appointment to non-existent user with ID {request.Assignment.UserID}");
            }

            var appointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.ID == request.Assignment.AppointmentID, null, cancellationToken)).SingleOrDefault();

            if (appointment == null)
            {
                throw new ApiBadRequestException($"Cannot assignn user to non-existent appointment with ID {request.Assignment.AppointmentID}");
            }

            appointment.UserID = request.Assignment.UserID;
            await _unitOfWork.Save(cancellationToken);
            return _mapper.Map<ApiAppointment>(appointment);
        }
    }
}

