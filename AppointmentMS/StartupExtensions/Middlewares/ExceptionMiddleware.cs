using System;
using System.Net;
using System.Text.Json;
using AppointmentMS.Api.Web.StartupExtensions.Exceptions;
using Npgsql;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppointmentMS.Api.Web.StartupExtensions.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        public async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            switch (exception)
            {
                case ApiBadRequestException:
                    await WriteResponse(context, exception, (int)HttpStatusCode.BadRequest);
                    break;
                case PostgresException:
                    await WriteResponse(context, exception, (int)HttpStatusCode.InternalServerError);
                    break;
                case UnauthorizedAccessException:
                    await WriteResponse(context, exception, (int)HttpStatusCode.Unauthorized);
                    break;
                case BadHttpRequestException:
                    await WriteResponse(context, exception, (int)HttpStatusCode.BadRequest);
                    break;
                case ValidationException:
                    await HandleValidationException(context, (ValidationException) exception, (int)HttpStatusCode.BadRequest);
                    break;
                case SystemException:
                    await WriteResponse(context, exception, (int)HttpStatusCode.ServiceUnavailable);
                    break;
                default:
                    await WriteResponse(context, exception, (int)HttpStatusCode.InternalServerError);
                    break;
            }
        }

        private async Task HandleValidationException(HttpContext context, ValidationException exception, int statusCode)
        {
            var errors = exception.ErrorMessages;
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var errorDetails = new List<ErrorDetails>() { };
            foreach (var error in errors)
            {
                errorDetails.Add(new ErrorDetails
                {
                    StatusCode  = context.Response.StatusCode,
                    ErrorMessage = error.Description  ?? exception.Message
                });
            }
            var result = JsonSerializer.Serialize(errorDetails);
            await context.Response.WriteAsync(result);
        }

        private async Task WriteResponse(HttpContext context, Exception exception, int statusCode)
        {
            object contentMessage = null;
            string exceptionMessage = exception.Message;

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            var errorDetails = new List<ErrorDetails>() {
                new ErrorDetails()
                {
                    StatusCode = context.Response.StatusCode,
                    ErrorMessage = contentMessage?.ToString() ?? exceptionMessage
                }
            };

            var result = JsonSerializer.Serialize(errorDetails);
            await context.Response.WriteAsync(result);
        }

        public class ErrorDetails
        {
            public int StatusCode { get; set; }
            public string ErrorMessage { get; set; }
            public override string ToString()
            {
                return JsonSerializer.Serialize(this);
            }
        }
    }
}

