using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IUserRolesRepository : IGenericRepository<UserRole>
    {
        Task<bool> Delete(UserRole userRoles, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class UserRolesRepository : GenericRepository<UserRole>, IUserRolesRepository
    {
        private readonly AppointmentMSDbContext _db;
        public UserRolesRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(UserRole userRole, CancellationToken cancellationToken = default)
        {
            _db.UserRoles.Remove(userRole);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

