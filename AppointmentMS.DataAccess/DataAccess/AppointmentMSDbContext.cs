using AppointmentMS.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppointmentMS.DataAccess.DataAccess
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public partial class AppointmentMSDbContext : IdentityDbContext<User, Role, Guid>
    {
        public AppointmentMSDbContext(DbContextOptions<AppointmentMSDbContext> options) : base(options)
        {
        }
        public virtual DbSet<Appointment> Appoinments { get; set; }
        public virtual DbSet<Branch> Branches { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<OfferedServicesBranch> OfferedServicesBranch { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.ID);
            });
            modelBuilder.Entity<Appointment>().ToTable("Appointments");

            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<OfferedServicesBranch>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.ID);
            });
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<UserRole>().ToTable("UserRoles");
            modelBuilder.Entity<UserRole>(b =>
            {
                b.HasKey(ur => new { ur.UserID, ur.RoleID});
            });

            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
            modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
        }
    }
}



