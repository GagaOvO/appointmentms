using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IUsersRepository : IGenericRepository<User>
    {
        Task<bool> Delete(User user, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class UsersRepository : GenericRepository<User>, IUsersRepository
    {
        private readonly AppointmentMSDbContext _db;
        public UsersRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(User user, CancellationToken cancellationToken = default)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

