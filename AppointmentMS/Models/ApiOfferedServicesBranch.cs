using System;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.Api.Web.Models
{
	public class ApiOfferedServicesBranch
	{
        public Guid ID { get; set; }
        public Guid BranchID { get; set; }
        public Guid ServiceID { get; set; }

        public Branch Branch { get; set; }
        public Service Service { get; set; }
    }
}

