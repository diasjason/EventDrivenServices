using System;
using Microsoft.EntityFrameworkCore;
using Polly;
using Serilog;

namespace BWS.Deal.EventHandler.DataAccess
{
    public static class DBInitializer
    {
        public static void Initialize(DealManagementDBContext context)
        {
            Log.Information("Ensure Deal Database");

            Policy
            .Handle<Exception>()
            .WaitAndRetry(5, r => TimeSpan.FromSeconds(5), (ex, ts) => { Log.Error("Error connecting to DB. Retrying in 5 sec."); })
            .Execute(() => context.Database.Migrate());

            Log.Information("Deal Database available");
        }
    }
}
