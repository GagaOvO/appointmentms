using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IServicesRepository : IGenericRepository<Service>
    {
        Task<bool> Delete(Service service, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class ServicesRepository : GenericRepository<Service>, IServicesRepository
    {
        private readonly AppointmentMSDbContext _db;
        public ServicesRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Service service, CancellationToken cancellationToken = default)
        {
            _db.Services.Remove(service);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

