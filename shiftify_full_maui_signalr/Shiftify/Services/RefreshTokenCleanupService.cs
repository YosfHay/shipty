using Microsoft.Extensions.Hosting;
using Shiftify.Data;

namespace Shiftify.Services
{
    public class RefreshTokenCleanupService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<RefreshTokenCleanupService> _logger;
        public RefreshTokenCleanupService(IServiceProvider sp, ILogger<RefreshTokenCleanupService> logger) { _sp = sp; _logger = logger; }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var expired = db.RefreshTokens.Where(r => r.Expires <= DateTime.UtcNow).ToList();
                    if (expired.Any())
                    {
                        db.RefreshTokens.RemoveRange(expired);
                        db.SaveChanges();
                        _logger.LogInformation($"Removed {expired.Count} expired refresh tokens.");
                    }
                }
                catch (Exception ex) { _logger.LogError(ex, "Error cleaning refresh tokens"); }
                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
        }
    }
}
