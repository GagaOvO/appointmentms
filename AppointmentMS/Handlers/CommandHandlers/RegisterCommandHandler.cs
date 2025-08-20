using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Models.Enums;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using AppointmentMS.DataAccess.Models;
using AppointmentMS.DataAccess.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class RegisterCommand : IRequest<ApiUser>
    {
        public ApiUser User { get; set; }
        public string? RoleName { get; set; }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiUser>
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper  _mapper;

        public RegisterCommandHandler(UserManager<User> userManager, RoleManager<Role> roleManager, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiUser> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            request.User.ID = Guid.NewGuid();
            var mappedUser = _mapper.Map<User>(request.User);

            var result = await _userManager.CreateAsync(mappedUser, request.User.Password);
            if (result.Succeeded)
            {
                // Assign default role or request role if created by Admin
                var role = await _roleManager.FindByNameAsync( request.RoleName ?? UserRoles.GUEST.ToString());
                if (role is not null)
                {
                    var assignRoleToUser =
                        new UserRole { UserId = request.User.ID.ToString(), RoleId = role.Id };
                    await _unitOfWork.UserRolesRepository.Insert(assignRoleToUser, cancellationToken);
                    await _unitOfWork.Save();
                    return request.User;
                }
                throw new Exception($"Registration unsucccessful . Reason: Cannot find role with name{request.RoleName}");
            }

            throw new ValidationException("Registration unsucccessful", result.Errors.ToList());
        }
    }
}

