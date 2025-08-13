using System;
using AppointmentMS.DataAccess.DataAccess;
using AppointmentMS.DataAccess.Models;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IUsersRepository : IGenericRepository<Users>
    {
        Task<bool> Delete(Users users, CancellationToken cancellationToken = default);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class UsersRepository : GenericRepository<Users>, IUsersRepository
    {
        private readonly AppointmentMSDbContext _db;
        public UsersRepository(AppointmentMSDbContext appointMentMSDbContext) : base(appointMentMSDbContext)
        {
            _db = appointMentMSDbContext;
        }

        public async Task<bool> Delete(Users users, CancellationToken cancellationToken = default)
        {
            _db.Users.Remove(users);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

