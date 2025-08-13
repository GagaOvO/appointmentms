using System;
using AppointmentMS.DataAccess.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace AppointmentMS.Api.Web.Extensions
{
	public static  class MigrationExtensions
	{
		public static void CommitMigrations(this IApplicationBuilder app)
		{
			using IServiceScope serviceScope = app.ApplicationServices.CreateScope();
			using AppointmentMSDbContext appointmentMSDbContext = serviceScope.ServiceProvider.GetRequiredService<AppointmentMSDbContext>();

			appointmentMSDbContext.Database.Migrate();
        }
	}
}

