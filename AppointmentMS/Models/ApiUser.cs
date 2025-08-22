using System;
namespace AppointmentMS.Api.Web.Models
{
	public class ApiUser
	{
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

