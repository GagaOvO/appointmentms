using System;
using AppointmentMS.Api.Web.Models;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace AppointmentMS.Api.Web.Services
{
    public interface IEmailSenderService
    {
        Task SendAppoinmentBookingConfirmation(ApiAppointment appointment, CancellationToken cancellationToken);
    }

	public class EmailSenderService: IEmailSenderService
    {
        private readonly SMTPSettings _smtpSettings;
        private readonly IGetAppointmentsService _getAppointmentsService;

        public EmailSenderService(IOptions<SMTPSettings> smtpSettings, IGetAppointmentsService getAppointmentsService)
		{
            _smtpSettings = smtpSettings.Value;
            _getAppointmentsService = getAppointmentsService;
		}

        public async Task SendAppoinmentBookingConfirmation(ApiAppointment appointment, CancellationToken cancellationToken)
        {
            ApiAppointment appointmentToSend;

            if (appointment.GuestEmail != null)
            {
                appointmentToSend = await _getAppointmentsService.GetAppointment(appointment.UserID, cancellationToken);
                if (appointmentToSend != null)
                    await SendEmail(appointment.GuestEmail, appointmentToSend.Branch.Name, appointment.DateTimeScheduled);
                return;
            }

            appointmentToSend = await _getAppointmentsService.GetAppointment(appointment.UserID, cancellationToken);
            if(appointmentToSend != null)
                await SendEmail(appointmentToSend.User.Email, appointmentToSend.Branch.Name, appointment.DateTimeScheduled);

        }

        private async Task SendEmail(string email, string branchName, DateTime scheduledForTime)
        {
            var body = new TextPart(TextFormat.Html);
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Appoinment Management Systems", "apms@co.rw"));
            message.To.Add(new MailboxAddress(null, email));

            message.Subject = "Appointment Confirmation";

            body.Text = $"Your appointment at {branchName} is scheduled for:" +
                $"{scheduledForTime.Year}/{scheduledForTime.Month}/{scheduledForTime.Day} at {scheduledForTime.Hour}:{scheduledForTime.Minute}";

            message.Body = body;

            var client = new SmtpClient();
            await client.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port);
            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
    }
}

