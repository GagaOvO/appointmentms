using System;
namespace AppointmentMS.Api.Web.Models
{
	public class ApiAppointment
	{
        public Guid ID { get; set; }
        public Guid serviceID { get; set; }
        public Guid branchID { get; set; }
        public Boolean isCancelled { get; set; }
        public Guid userID { get; set; }
        public DateTime dateTimeScheduled { get; set; }

        public string? guestEmail { get; set; }
    }
}

