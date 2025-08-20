using System;
namespace AppointmentMS.Api.Web
{
	public class APMSSettings
	{
        public string JWTSecret { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}

