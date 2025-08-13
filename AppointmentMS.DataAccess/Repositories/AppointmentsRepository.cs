using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IAppointmentsRepository : IGenericRepository<Appointments>
    {
        Task<bool> Delete(Appointments appointments, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class AppointmentsRepository : GenericRepository<Appointments>, IAppointmentsRepository
    {
        private readonly AppointmentMSDbContext _db;
        public AppointmentsRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Appointments appointments, CancellationToken cancellationToken = default)
        {
            _db.Appoinments.Remove(appointments);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

