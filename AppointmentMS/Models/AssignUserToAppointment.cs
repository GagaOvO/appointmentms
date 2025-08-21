using System;
namespace AppointmentMS.Api.Web.Models
{
	public class AssignUserToAppointment
	{
        public Guid AppointmentID { get; set; }
        public Guid UserID { get; set; }
    }
}

