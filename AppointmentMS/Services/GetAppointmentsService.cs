using System;
using System.Threading;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;

namespace AppointmentMS.Api.Web.Services
{
	public interface IGetAppointmentsService
	{
		Task<ApiAppointment> GetAppointment(Guid userId, CancellationToken cancellationToken);
        Task<ApiAppointment> GetAppointmentByDate(Guid userId, DateTime appointmentDate, CancellationToken cancellationToken);
    }

    public class GetAppointmentsService : IGetAppointmentsService
	{
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAppointmentsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiAppointment> GetAppointment(Guid userId, CancellationToken cancellationToken)
        {
            var appointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
                        app.UserID == userId, null, cancellationToken, "User", "Branch")).FirstOrDefault();

            return _mapper.Map<ApiAppointment>(appointment);
        }

        public async Task<ApiAppointment> GetAppointmentByDate(Guid userId, DateTime appointmentDate, CancellationToken cancellationToken)
        {
            var appointment = (await _unitOfWork.AppointmentsRepository.GetAsync(app =>
            app.UserID == userId && app.DateTimeScheduled.Date == appointmentDate.Date, null, cancellationToken, "User", "Branch")).FirstOrDefault();

            return _mapper.Map<ApiAppointment>(appointment);
        }
    }
}

