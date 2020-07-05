using Microsoft.EntityFrameworkCore;
using Polly;
using System;
using BWS.PropertyManagement.Model;

namespace BWS.PropertyManagement.DataAccess
{
    public class PropertyManagementDBContext : DbContext
    {
        public PropertyManagementDBContext(DbContextOptions<PropertyManagementDBContext> options) : base(options)
        {

        }

        public DbSet<Property> Property { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Property>().HasKey(m => m.PropertyId);
            builder.Entity<Property>().ToTable("Property");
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
