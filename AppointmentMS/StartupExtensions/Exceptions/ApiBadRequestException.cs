using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.StartupExtensions.Exceptions
{
    public class ApiBadRequestException : Exception
    {
        public string Message { get; }

        public ApiBadRequestException(string message) : base(message)
        {
            Message = message;
        }
    }
}

