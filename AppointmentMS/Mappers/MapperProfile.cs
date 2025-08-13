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
            this.CreateMap<ApiUser, Users>();
            this.CreateMap<Users, ApiUser>();
        }
    }
}

