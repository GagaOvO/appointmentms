using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IBranchesRepository : IGenericRepository<Branche>
    {
        Task<bool> Delete(Branche branche, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class BranchesRepository : GenericRepository<Branche>, IBranchesRepository
    {
        private readonly AppointmentMSDbContext _db;
        public BranchesRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Branche branche, CancellationToken cancellationToken = default)
        {
            _db.Branches.Remove(branche);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

