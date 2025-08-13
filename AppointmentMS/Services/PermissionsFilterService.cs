using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.Services
{
	public class PermissionsFilterService
	{
		public PermissionsFilterService()
		{
		}

		public bool HasPermissionRole(AuthorizationFilterContext filterContext, string roleName)
		{

		}
	}
}

