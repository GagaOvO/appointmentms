using System;
using System.Xml.Linq;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IAppointmentsRepository : IGenericRepository<Appointment>
    {
        Task<bool> Delete(Appointment appointment, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class AppointmentsRepository : GenericRepository<Appointment>, IAppointmentsRepository
    {
        private readonly AppointmentMSDbContext _db;
        public AppointmentsRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Appointment appointment, CancellationToken cancellationToken = default)
        {
            _db.Appoinments.Remove(appointment);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

