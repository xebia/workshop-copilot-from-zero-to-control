using FlightDispatch.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace FlightDispatch.Web.Data;

public class FlightDispatchDbContext : DbContext
{
    public FlightDispatchDbContext(DbContextOptions<FlightDispatchDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aircraft> Aircraft => Set<Aircraft>();

    public DbSet<ScheduledFlight> ScheduledFlights => Set<ScheduledFlight>();

    public DbSet<AircraftAssignment> AircraftAssignments => Set<AircraftAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aircraft>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.TailNumber).IsRequired();
            entity.Property(a => a.Model).IsRequired();
            entity.Property(a => a.SeatCapacity).IsRequired();
        });

        modelBuilder.Entity<ScheduledFlight>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.FlightNumber).IsRequired();
            entity.Property(f => f.Origin).IsRequired();
            entity.Property(f => f.Destination).IsRequired();
            entity.Property(f => f.DepartureTimeUtc).IsRequired();
            entity.Property(f => f.ArrivalTimeUtc).IsRequired();
        });

        modelBuilder.Entity<AircraftAssignment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AssignedAtUtc).IsRequired();

            entity.HasOne(x => x.Aircraft)
                .WithMany(a => a.Assignments)
                .HasForeignKey(x => x.AircraftId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ScheduledFlight)
                .WithMany(f => f.Assignments)
                .HasForeignKey(x => x.ScheduledFlightId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
