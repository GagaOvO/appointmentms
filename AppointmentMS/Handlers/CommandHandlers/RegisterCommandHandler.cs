using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Models.Enums;
using AppointmentMS.DataAccess.Models;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class RegisterCommand : IRequest<(bool, string)>
    {
        public ApiUser User { get; set; }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, (bool, string)>
    {
        private readonly UserManager<Users> _userManager;
        private readonly IMapper  _mapper;

        public RegisterCommandHandler(UserManager<Users> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<(bool, string)> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            request.User.ID = Guid.NewGuid();
            var mappedUser = _mapper.Map<Users>(request.User);

            var result = await _userManager.CreateAsync(mappedUser, request.User.Password);
            if (result.Succeeded)
            {
                // Assign default role or request role if created by Admin
                await _userManager.AddToRoleAsync(mappedUser, request.User.Role ?? UserRoles.GUEST.ToString());
                return (true,  "Registration Succcessful");
            }

            return (false, "Registration unsucccessful");
        }
    }
}

