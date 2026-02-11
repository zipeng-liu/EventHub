using Event.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Event.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<EventItem> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EventBooking> Bookings { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<EventTag> EventTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Explicitly set table names
            modelBuilder.Entity<EventItem>().ToTable("EventItems");
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<EventBooking>().ToTable("EventBookings");
            modelBuilder.Entity<Tag>().ToTable("Tags");
            modelBuilder.Entity<EventTag>().ToTable("EventTags");

            // Configure the primary key for EventTag (junction table)
            modelBuilder.Entity<EventTag>()
                .HasKey(et => new { et.EventId, et.TagId });

            // Configure the relationships
            modelBuilder.Entity<EventTag>()
                .HasOne(et => et.Event)
                .WithMany(e => e.EventTags)
                .HasForeignKey(et => et.EventId);

            modelBuilder.Entity<EventTag>()
                .HasOne(et => et.Tag)
                .WithMany(t => t.EventTags)
                .HasForeignKey(et => et.TagId);

            modelBuilder.Entity<EventBooking>()
                .HasOne(eb => eb.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(eb => eb.EventId);

            modelBuilder.Entity<EventBooking>()
                .HasOne(eb => eb.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(eb => eb.UserId);

            modelBuilder.Entity<EventItem>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId);
        }
    }
}