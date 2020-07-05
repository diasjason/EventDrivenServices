using BWS.Deal.EventHandler.Model;
using Microsoft.EntityFrameworkCore;

namespace BWS.Deal.EventHandler.DataAccess
{
    public class DealManagementDBContext : DbContext
    {
        public DealManagementDBContext()
        { }

        public DealManagementDBContext(DbContextOptions<DealManagementDBContext> options) : base(options)
        { }

        public DbSet<Property> Property { get; set; }
        public DbSet<Model.Deal> Deal { get; set; }
        public DbSet<Contact> Contact { get; set; }
    }
}
