using System;
namespace AppointmentMS.DataAccess.Models
{
	public class Appointment
	{
        public Guid ID { get; set; }
        public Guid ServiceID { get; set; }
        public Guid BranchID { get; set; }
        public Boolean isCancelled { get; set; }
        public Guid UserID { get; set; }
        public DateTime DateTimeScheduled { get; set; }
        public Guid AssignedTo { get; set; }

        public User User { get; set; }
        public Branch Branch { get; set; }
    }
}

