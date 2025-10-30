using Helpdesk.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Data
{
    public class HelpdeskContext : DbContext
    {
        public HelpdeskContext(DbContextOptions<HelpdeskContext> options) : base(options) { }

        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>()
                .HasIndex(t => new { t.Status, t.Priority });
            base.OnModelCreating(modelBuilder);
        }
    }
}
