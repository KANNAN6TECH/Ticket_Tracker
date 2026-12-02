using Microsoft.EntityFrameworkCore;
using Ticket_Tracker.API.Enums;
using Ticket_Tracker.API.Models;

namespace Ticket_Tracker.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Tickets> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Tickets>(entity =>
            {
                entity.ToTable("Tickets");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Title).HasMaxLength(100).IsRequired();

                entity.Property(t => t.Description).HasMaxLength(1000).IsRequired();

                entity.Property(t => t.Email).HasMaxLength(255).IsRequired();

                // Priority: Low = 1, Medium = 2, High = 3
                entity.Property(t => t.Priority).HasConversion<int>().HasDefaultValue(TicketPriority.Medium).IsRequired();

                // Status: Open = 1, InProgress = 2, Closed = 3
                entity.Property(t => t.Status).HasConversion<int>().HasDefaultValue(TicketStatus.Open).IsRequired();
                                
                entity.Property(t => t.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()").ValueGeneratedOnAdd().IsRequired();
            });
        }
    }
}
