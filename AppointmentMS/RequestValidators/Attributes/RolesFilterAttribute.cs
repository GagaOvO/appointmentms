using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.RequestValidators
{
	public class RolesFilterAttribute : TypeFilterAttribute
	{
        public RolesFilterAttribute(string[]  roleNames) : base(typeof(RolesRequestValidator))
        {
            Arguments = new object[] { roleNames };
        }
    }
}

