using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.DataAccess.Models
{
	public class Role : IdentityRole
	{
		public string Id { get; set; }
		public string Name { get; set; }
	}
}

