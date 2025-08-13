using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IServicesRepository : IGenericRepository<Services>
    {
        Task<bool> Delete(Services services, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class ServicesRepository : GenericRepository<Services>, IServicesRepository
    {
        private readonly AppointmentMSDbContext _db;
        public ServicesRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Services services, CancellationToken cancellationToken = default)
        {
            _db.Services.Remove(services);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

