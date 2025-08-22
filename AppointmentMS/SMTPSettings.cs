using System;
namespace AppointmentMS.Api.Web
{
	public class SMTPSettings
	{
        public required string Host { get; set; }
        public required int Port { get; set; }
    }
}

