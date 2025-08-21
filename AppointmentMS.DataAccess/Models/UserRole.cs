using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.DataAccess.Models
{
	public class UserRole
    {
        public Guid UserID { get; set; }
        public Guid RoleID { get; set; }

        public User User { get; set; }
        public Role Role { get; set; }
    }
}

