using Microsoft.AspNetCore.Mvc;

namespace AppointmentMS.Api.Web.RequestValidators
{
	public class RolesFilterAttribute : TypeFilterAttribute
    {
        public RolesFilterAttribute(string[] roles) : base(typeof(RolesRequestValidator))
        {
            Arguments = new object[] { roles };
        }
    }
}

