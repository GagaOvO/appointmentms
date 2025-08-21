using System;
namespace AppointmentMS.DataAccess.Models
{
	public class OfferedServicesBranch
	{
        public Guid ID { get; set; }
        public Guid BranchID { get; set; }
        public Guid ServiceID { get; set; }

        public Branch Branch { get; set; }
        public Service Service { get; set; }
    }
}

