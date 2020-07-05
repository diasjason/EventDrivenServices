using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BWS.ContactManagement.Model;
using Polly;
using System;

namespace BWS.ContactManagement.DataAccess
{
    public class ContactManagementDBContext : DbContext
    {
        public ContactManagementDBContext(DbContextOptions<ContactManagementDBContext> options) : base(options)
        {

        }

        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Contact>().HasKey(m => m.ContactId);
            builder.Entity<Contact>().ToTable("Contact");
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
