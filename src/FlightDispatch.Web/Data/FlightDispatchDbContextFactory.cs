using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FlightDispatch.Web.Data;

// Used by 'dotnet ef' at design time so migrations can be created without running the app.
public class FlightDispatchDbContextFactory : IDesignTimeDbContextFactory<FlightDispatchDbContext>
{
    public FlightDispatchDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FlightDispatchDbContext>()
            .UseSqlite("Data Source=App_Data/flightdispatch.db")
            .Options;

        return new FlightDispatchDbContext(options);
    }
}
