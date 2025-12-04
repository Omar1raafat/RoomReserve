// DBContexts/RoomReserveDbContext.cs
using Microsoft.EntityFrameworkCore;
using RoomReserve.Core.Entities;

namespace RoomReserve.Infrastructure.DBContexts
{
    public class RoomReserveDbContext : DbContext
    {
        public RoomReserveDbContext(DbContextOptions<RoomReserveDbContext> options)
            : base(options)
        {
        }

        // Tell EF Core about our tables
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<RecurringBooking> RecurringBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Configure Relationships ---
            modelBuilder.Entity<User>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.Organizer)
                .HasForeignKey(b => b.OrganizerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.RecurringBookings)
                .WithOne(rb => rb.Organizer)
                .HasForeignKey(rb => rb.OrganizerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasMany(r => r.RecurringBookings)
                .WithOne(rb => rb.Room)
                .HasForeignKey(rb => rb.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecurringBooking>()
                .HasMany(rb => rb.ChildBookings)
                .WithOne(b => b.RecurringBooking)
                .HasForeignKey(b => b.RecurringBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Configure Indexes ---
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}