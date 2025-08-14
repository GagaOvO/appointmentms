using System;
using AppointmentMS.DataAccess.DataAccess;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IUnitOfWork
    {
        Task Save();
        Task Save(CancellationToken cancellationToken);
        IAppointmentsRepository AppointmentsRepository { get; }
        IBranchesRepository BranchesRepository { get; }
        IServicesRepository ServicesRepository { get; }
        IUsersRepository UsersRepository { get; }
        IOfferedServicesBranchRepository OfferedServicesBranchRepository { get; }
        IUserRolesRepository UserRolesRepository { get; }
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppointmentMSDbContext _db;
        private IAppointmentsRepository _appointmentsRepository;
        private IBranchesRepository _branchesRepository;
        private IServicesRepository _servicesRepository;
        private IUsersRepository _usersRepository;
        private IOfferedServicesBranchRepository _offeredServicesBranchRepository;
        private IUserRolesRepository _userRolesRepository;

        public UnitOfWork(AppointmentMSDbContext appointmentMSContext)
        {
            _db = appointmentMSContext;
        }

        public IAppointmentsRepository AppointmentsRepository
        {
            get
            {
                if (this._appointmentsRepository == null)
                {
                    this._appointmentsRepository = new AppointmentsRepository(_db);
                }
                return _appointmentsRepository;
            }
        }

        public IBranchesRepository BranchesRepository
        {
            get
            {
                if (this._branchesRepository == null)
                {
                    this._branchesRepository = new BranchesRepository(_db);
                }
                return _branchesRepository;
            }
        }

        public IServicesRepository ServicesRepository
        {
            get
            {
                if (this._servicesRepository == null)
                {
                    this._servicesRepository = new ServicesRepository(_db);
                }
                return _servicesRepository;

            }
        }

        public IUsersRepository UsersRepository
        {
            get
            {
                if (this._usersRepository == null)
                {
                    this._usersRepository = new UsersRepository(_db);
                }
                return _usersRepository;

            }
        }

        public IOfferedServicesBranchRepository OfferedServicesBranchRepository
        {
            get
            {
                if (this._offeredServicesBranchRepository == null)
                {
                    this._offeredServicesBranchRepository = new OfferedServicesBranchRepository(_db);
                }
                return _offeredServicesBranchRepository;

            }
        }

        public IUserRolesRepository UserRolesRepository
        {
            get
            {
                if (this._userRolesRepository == null)
                {
                    this._userRolesRepository = new UserRolesRepository(_db);
                }
                return _userRolesRepository;

            }
        }


        public async Task Save()
        {
            await _db.SaveChangesAsync();
        }

        public async Task Save(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}

