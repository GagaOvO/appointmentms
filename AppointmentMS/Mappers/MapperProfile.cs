using System;
using AppointmentMS.Api.Web.Models;
using AppointmentMS.DataAccess.Models;
using AutoMapper;

namespace AppointmentMS.Api.Web.Mappers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<ApiUser, User>();
            this.CreateMap<User, ApiUser>();

            this.CreateMap<ApiAppointment, Appointment>();
            this.CreateMap<Appointment, ApiAppointment>();

            this.CreateMap<ApiBranch, Branch>();
            this.CreateMap<Branch, ApiBranch>();

            this.CreateMap<ApiOfferedServicesBranch, OfferedServicesBranch>();
            this.CreateMap<OfferedServicesBranch, ApiOfferedServicesBranch>();
        }
    }
}

