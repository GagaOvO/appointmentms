using System.Security.Claims;
using AppointmentMS.DataAccess.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.RequestValidators
{
	public class RolesFilterAttribute : Attribute, IAuthorizationFilter
	{
        private readonly string roleName;
        public RolesFilterAttribute(string role)
        {
            roleName = role;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {

            if(!context.HttpContext.User.HasClaim(x => x.Type == "UserId"))
            {
                context.Result = new ForbidResult();
            }
        }
    }
}

