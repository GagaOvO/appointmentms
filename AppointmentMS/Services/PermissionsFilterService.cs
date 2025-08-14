using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppointmentMS.Api.Web.Services
{
	public interface IPermissionsFilterService
	{
		Task<bool> HasPermissionRole(AuthorizationFilterContext filterContext, string[] roleNames, CancellationToken cancellation);
	}

	public class PermissionsFilterService : IPermissionsFilterService 
	{
        private readonly UserManager<User> _userManager;
		private readonly IUnitOfWork _unitOfWork;


        public PermissionsFilterService(UserManager<User> userManager, IUnitOfWork unitOfWork)
		{
			_userManager = userManager;
			_unitOfWork = unitOfWork;
		}

        public async Task<bool> HasPermissionRole(AuthorizationFilterContext filterContext, string[] roleNames, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(filterContext.HttpContext.User);
			if(user  == null)
			{
				return false;
			}

			var userRoles = (await _unitOfWork.UserRolesRepository.GetAsync(urr => urr.UserId == user.Id, null, cancellationToken, "User","Role")).ToList();
			if(userRoles.Any(x => roleNames.ToList().Contains(x.Role.Name)))
			{
				return true;
			}

			return false;
        }
    }
}


