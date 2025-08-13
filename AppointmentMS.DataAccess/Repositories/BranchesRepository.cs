using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IBranchesRepository : IGenericRepository<Branches>
    {
        Task<bool> Delete(Branches branches, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class BranchesRepository : GenericRepository<Branches>, IBranchesRepository
    {
        private readonly AppointmentMSDbContext _db;
        public BranchesRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Branches branches, CancellationToken cancellationToken = default)
        {
            _db.Branches.Remove(branches);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

