using AppointmentMS.DataAccess.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppointmentMS.DataAccess.DataAccess
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public partial class AppointmentMSDbContext : IdentityDbContext<Users>
    {
        public AppointmentMSDbContext(DbContextOptions<AppointmentMSDbContext> options) : base(options)
        {
        }
        public virtual DbSet<Appointments> Appoinments { get; set; }
        public virtual DbSet<Branches> Branches { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<OfferedServicesBranch> OfferedServicesBranch { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Appointments>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<Branches>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<Services>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

            modelBuilder.Entity<Users>(entity =>{});

            modelBuilder.Entity<OfferedServicesBranch>(entity =>
            {
                entity.HasKey(e => e.ID);
            });

        }
    }
}



