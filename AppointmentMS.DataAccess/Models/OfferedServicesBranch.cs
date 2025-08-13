using System;
namespace AppointmentMS.DataAccess.Models
{
	public class OfferedServicesBranch
	{
        public Guid ID { get; set; }
        public Guid branchID { get; set; }
        public Guid serviceID { get; set; }
    }
}

