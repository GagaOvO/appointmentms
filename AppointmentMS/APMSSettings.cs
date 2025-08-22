using System;
namespace AppointmentMS.Api.Web
{
	public class APMSSettings
	{
        public required string JWTSecret { get; set; }
        public required string Issuer { get; set; }
        public required string Audience { get; set; }
    }
}

