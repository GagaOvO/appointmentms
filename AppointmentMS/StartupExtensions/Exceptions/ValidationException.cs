using System;
using Microsoft.AspNetCore.Identity;

namespace AppointmentMS.Api.Web.StartupExtensions.Exceptions
{
	public class ValidationException  : Exception
	{
        public string Message { get; }
        public List<IdentityError> ErrorMessages { get; }

        public ValidationException(string message, List<IdentityError> errors) : base(message)
        {
            Message = message;
            ErrorMessages = errors ?? new List<IdentityError>();
        }
    }
}

