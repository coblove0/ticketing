using Microsoft.EntityFrameworkCore;
using Ticketing.Api.Domain;

namespace Ticketing.Api.Data;

public class TicketingDbContext(DbContextOptions<TicketingDbContext> options)
    : DbContext(options)
{
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Event> Events => Set<Event>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Venue>(b =>
        {
            b.ToTable("venues", "catalog");
            b.Property(v => v.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Seat>(b =>
        {
            b.ToTable("seats", "catalog");
            b.HasIndex(s => new { s.VenueId, s.Row, s.Number }).IsUnique();
        });

        modelBuilder.Entity<Booking>(b =>
        {
            b.ToTable("bookings", "booking");

            b.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            b.HasIndex(x => new { x.EventId, x.SeatId })
                .IsUnique()
                .HasFilter("status IN ('Held', 'Confirmed')");
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events", "catalog");

            b.Property(e => e.Title).HasMaxLength(200);

            b.HasOne<Venue>()
                .WithMany()
                .HasForeignKey(e => e.VenueId);
        });
    }
}