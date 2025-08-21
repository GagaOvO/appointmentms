using System;
namespace AppointmentMS.Api.Web.Models
{
	public class ApiAppointment
	{
        public Guid ID { get; set; }
        public Guid ServiceID { get; set; }
        public Guid BranchID { get; set; }
        public Boolean isCancelled { get; set; }
        public Guid UserID { get; set; }
        public DateTime DateTimeScheduled { get; set; }
        public Guid AssignedTo { get; set; }

        public string? GuestEmail { get; set; }
    }
}

