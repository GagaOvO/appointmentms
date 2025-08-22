using System;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.Api.Web.Models
{
	public class ApiAppointment
	{
        public Guid ID { get; set; }
        public Guid ServiceID { get; set; }
        public Guid BranchID { get; set; }
        public bool isCancelled { get; set; }
        public Guid UserID { get; set; }
        public DateTime DateTimeScheduled { get; set; }
        public Guid? AssignedTo { get; set; }

        public string? GuestName { get; set; }
        public string? GuestEmail { get; set; }

        public ApiUser? User { get; set; }
        public ApiBranch? Branch { get; set; }
    }
}

