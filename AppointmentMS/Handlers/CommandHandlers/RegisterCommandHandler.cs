using AppointmentMS.Api.Web.Models;
using AppointmentMS.Api.Web.Models.Enums;
using AppointmentMS.DataAccess.Models;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.Handlers.CommandHandlers
{
    public class RegisterCommand : IRequest<ApiUser>
    {
        public ApiUser User { get; set; }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiUser>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper  _mapper;

        public RegisterCommandHandler(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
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
                await _userManager.AddToRoleAsync(mappedUser, UserRoles.GUEST.ToString());
                return request.User;
            }

            var test = result.Errors.Select(x => x.Code.ToString()).FirstOrDefault().ToString();

            throw new Exception ($"Registration unsucccessful. Reason: {result.Errors.FirstOrDefault().ToString()}");
        }
    }
}

