using FlightDispatch.Web.Api;
using FlightDispatch.Web.Data;
using FlightDispatch.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var connectionString = builder.Configuration.GetConnectionString("FlightDispatch")
    ?? "Data Source=App_Data/flightdispatch.db";

// Resolve the SQLite file to an absolute path under the content root so the location is stable and loggable.
var resolvedConnectionString = SqliteConnectionStringResolver.ResolveToContentRoot(connectionString, builder.Environment.ContentRootPath);

builder.Services.AddDbContext<FlightDispatchDbContext>(options =>
    options.UseSqlite(resolvedConnectionString));

builder.Services.AddScoped<IFleetService, FleetService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

var app = builder.Build();

var databasePath = SqliteConnectionStringResolver.GetDataSourcePath(resolvedConnectionString);
app.Logger.LogInformation("SQLite database: {DatabasePath}", databasePath);

// One-off maintenance command: reset the database and exit without starting the web host.
if (args.Contains("--reset-database"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FlightDispatchDbContext>();
    db.Database.EnsureDeleted();
    db.Database.Migrate();
    SeedData.EnsureSeeded(db);
    app.Logger.LogInformation("Database reset complete.");
    return;
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FlightDispatchDbContext>();
    db.Database.Migrate();
    SeedData.EnsureSeeded(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapAircraftEndpoints();
app.MapFlightEndpoints();
app.MapAssignmentEndpoints();

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program;
