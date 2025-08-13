using System;
namespace AppointmentMS.DataAccess.Models
{
	public class Appointments
	{
        public Guid ID { get; set; }
        public Guid serviceID { get; set; }
        public Guid branchID { get; set; }
        public Boolean isCancelled { get; set; }
        public Guid userID { get; set; }
        public DateTime? dateTimeScheduled { get; set; }
    }
}

