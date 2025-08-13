using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IOfferedServicesBranchRepository : IGenericRepository<OfferedServicesBranch>
    {
        Task<bool> Delete(OfferedServicesBranch offeredServicesBranch, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class OfferedServicesBranchRepository : GenericRepository<OfferedServicesBranch>, IOfferedServicesBranchRepository
    {
        private readonly AppointmentMSDbContext _db;
        public OfferedServicesBranchRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(OfferedServicesBranch offeredServicesBranch, CancellationToken cancellationToken = default)
        {
            _db.OfferedServicesBranch.Remove(offeredServicesBranch);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

