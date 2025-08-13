//using System;
//using AppointmentMS.Api.Web.Models;
//using AppointmentMS.DataAccess.Repositories;
//using AutoMapper;
//using MediatR;

//namespace AppointmentMS.Api.Web.Handlers.QueryHandlers
//{
//    public class UsersQuery : IRequest<List<ApiUsers>> { }

//    public class UsersQueryHandler : IRequestHandler<UsersQuery, List<ApiUsers>>
//    {
//        private readonly IMapper _mapper;
//        private readonly IUnitOfWork _unitOfWork;

//        public UsersQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
//        {
//            _mapper = mapper;
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<List<ApiUsers>> Handle(UsersQuery request, CancellationToken cancellationToken)
//        {
//            var users = (await _unitOfWork.UsersRepository.GetAsync(null, null, cancellationToken)).ToList();

//            return _mapper.Map<List<ApiUsers>>(users);
//        }
//    }
//}

