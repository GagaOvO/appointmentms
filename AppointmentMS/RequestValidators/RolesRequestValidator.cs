using System;
using System.Security.Claims;
using AppointmentMS.Api.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.RequestValidators
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class RolesRequestValidator : AuthorizeAttribute, IAuthorizationFilter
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
            var user = context.HttpContext.User;
            if(user.Claims == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (!user.HasClaim(x => x.Type == "UserId"))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var userId = user.Claims.First(x =>  x.Type == "UserId").Value;

            var hasPermission = await _permissionsFilterService.HasPermissionRole(userId, _roleNames, CancellationToken.None);
            if (!hasPermission)
            {
                context.Result = new UnauthorizedObjectResult("Unauthorized Request");
                return;
            }
        }
    }
}

