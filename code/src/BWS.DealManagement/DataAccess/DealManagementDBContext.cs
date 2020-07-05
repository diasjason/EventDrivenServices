using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BWS.DealManagement.Model;
using Polly;
using System;

namespace BWS.DealManagement.DataAccess
{
    public class DealManagementDBContext : DbContext
    {
        public DealManagementDBContext(DbContextOptions<DealManagementDBContext> options) : base(options)
        {

        }

        public DbSet<Deal> Deals { get; set; }
        public DbSet<Contact> Contact { get; set; }
        public DbSet<Property> Property { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Deal>().HasKey(m => m.DealId);
            builder.Entity<Deal>().ToTable("Deal");
            base.OnModelCreating(builder);
        }

        public void MigrateDB()
        {
            Policy
                .Handle<Exception>()
                .WaitAndRetry(10, r => TimeSpan.FromSeconds(10))
                .Execute(() => Database.Migrate());
        }
    }
}
