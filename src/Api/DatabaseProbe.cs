using Microsoft.EntityFrameworkCore;
namespace PaikariFlow.Api;

public record DatabaseState(bool Ready, string Database, string Schema);
public record StatusResponse(string Application, string Milestone, string Status, string Database, string Schema);
public interface IDatabaseProbe { Task<DatabaseState> CheckAsync(CancellationToken cancellationToken); }
public sealed class DatabaseProbe(AppDbContext db, ILogger<DatabaseProbe> logger) : IDatabaseProbe
{
    public async Task<DatabaseState> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (!await db.Database.CanConnectAsync(cancellationToken))
                return new(false, "unavailable", "unknown");
            if ((await db.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
                return new(false, "connected", "migration-required");
            var marker = await db.SystemMetadata.AsNoTracking().SingleOrDefaultAsync(x => x.Id == 1, cancellationToken);
            return marker?.SchemaLabel == "milestone-1"
                ? new(true, "connected", "current") : new(false, "connected", "invalid");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            // Never log connection strings, credentials, or raw database exception text.
            logger.LogWarning("Database readiness failed ({ErrorType})", exception.GetType().Name);
            return new(false, "unavailable", "unknown");
        }
    }
}
