using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.DataAccess.Models
{
	public class UserRole  : IdentityUserRole<string>
    {
        public string UserId { get; set; }
        public string RoleID { get; set; }

        public User User { get; set; }
        public Role Role { get; set; }
    }
}

