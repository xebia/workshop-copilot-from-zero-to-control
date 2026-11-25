using FlightDispatch.Web.Domain;

namespace FlightDispatch.Web.Data;

public static class SeedData
{
    public static void EnsureSeeded(FlightDispatchDbContext context)
    {
        if (context.Aircraft.Any())
        {
            return;
        }

        context.Aircraft.AddRange(
            new Aircraft { Id = 1, TailNumber = "N100KH", Model = "Cessna 172", SeatCapacity = 4 },
            new Aircraft { Id = 2, TailNumber = "N200KH", Model = "Cessna 182", SeatCapacity = 4 },
            new Aircraft { Id = 3, TailNumber = "N300KH", Model = "Piper PA-28", SeatCapacity = 4 },
            new Aircraft { Id = 4, TailNumber = "N400KH", Model = "Beechcraft Bonanza", SeatCapacity = 6 },
            new Aircraft { Id = 5, TailNumber = "N500KH", Model = "Cirrus SR22", SeatCapacity = 5 });

        context.ScheduledFlights.AddRange(
            new ScheduledFlight { Id = 1, FlightNumber = "KH201", Origin = "KFFA", Destination = "KHSE", DepartureTimeUtc = new DateTime(2026, 8, 1, 14, 0, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 1, 15, 0, 0, DateTimeKind.Utc) },
            new ScheduledFlight { Id = 2, FlightNumber = "KH202", Origin = "KHSE", Destination = "KFFA", DepartureTimeUtc = new DateTime(2026, 8, 1, 18, 0, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 1, 19, 0, 0, DateTimeKind.Utc) },
            new ScheduledFlight { Id = 3, FlightNumber = "KH203", Origin = "KFFA", Destination = "W95", DepartureTimeUtc = new DateTime(2026, 8, 2, 15, 0, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 2, 16, 15, 0, DateTimeKind.Utc) },
            new ScheduledFlight { Id = 4, FlightNumber = "KH204", Origin = "W95", Destination = "KFFA", DepartureTimeUtc = new DateTime(2026, 8, 2, 19, 0, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 2, 20, 15, 0, DateTimeKind.Utc) },
            new ScheduledFlight { Id = 5, FlightNumber = "KH205", Origin = "KFFA", Destination = "KMQI", DepartureTimeUtc = new DateTime(2026, 8, 1, 14, 30, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 1, 15, 15, 0, DateTimeKind.Utc) },
            new ScheduledFlight { Id = 6, FlightNumber = "KH206", Origin = "KHSE", Destination = "KMQI", DepartureTimeUtc = new DateTime(2026, 8, 1, 15, 30, 0, DateTimeKind.Utc), ArrivalTimeUtc = new DateTime(2026, 8, 1, 16, 15, 0, DateTimeKind.Utc) });

        context.AircraftAssignments.AddRange(
            new AircraftAssignment { Id = 1, AircraftId = 1, ScheduledFlightId = 1, AssignedAtUtc = new DateTime(2026, 7, 15, 9, 0, 0, DateTimeKind.Utc) },
            new AircraftAssignment { Id = 2, AircraftId = 2, ScheduledFlightId = 2, AssignedAtUtc = new DateTime(2026, 7, 15, 9, 5, 0, DateTimeKind.Utc) });

        context.SaveChanges();
    }
}
