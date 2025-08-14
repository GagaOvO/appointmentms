using System;
using AppointmentMS.Api.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.RequestValidators
{
	public class RolesRequestValidator : IAuthorizationFilter
	{
        private readonly IPermissionsFilterService _permissionsFilterService;
        private readonly string[] _roleNames;

        public RolesRequestValidator(IPermissionsFilterService permissionsFilterService,  string[] roleNames)
		{
            _permissionsFilterService = permissionsFilterService;
            _roleNames = roleNames;
		}

        public async void OnAuthorization(AuthorizationFilterContext context)
        {
            var hasPermission = await _permissionsFilterService.HasPermissionRole(context, _roleNames, CancellationToken.None);
            if (!hasPermission)
            {
                context.Result = new UnauthorizedObjectResult("Unauthorized Request");
                return;
            }
        }
    }
}

