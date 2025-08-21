using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.DataAccess.Models
{
	public class Role : IdentityRole<Guid>
    {
		public Guid ID { get; set; }
		public string Name { get; set; }
	}
}

