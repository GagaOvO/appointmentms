using System;
using AppointmentMS.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.RequestValidators
{
	public class PermissionsFilter : IAuthorizationFilter
	{
        private readonly UserManager<Users> _userManager;
        private readonly string _roleName;

        public PermissionsFilter(UserManager<Users> userManager, string roleName)
		{
            _userManager = userManager;
            _roleName = roleName;
		}

        public async void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpUserId = context.HttpContext.User.FindFirst("UserId");
            var currentUser = await _userManager.GetUsersInRoleAsync(httpUserId);
        }
    }
}

