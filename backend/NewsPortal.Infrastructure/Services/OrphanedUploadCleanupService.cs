using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Infrastructure.Persistence;

namespace NewsPortal.Infrastructure.Services;

/// <summary>
/// Periodically deletes news images that exist on disk but are not referenced
/// by any news (left over from failed requests or older versions).
/// Files younger than the minimum age are never touched, so an upload that is
/// still being saved can not be removed.
///
/// Settings (all optional):
///   Uploads:CleanupEnabled       (default true)
///   Uploads:CleanupIntervalHours (default 24)
///   Uploads:OrphanMinAgeHours    (default 24)
/// </summary>
public sealed class OrphanedUploadCleanupService : BackgroundService
{
    private const string NewsFolder = "news";
    private const string DefaultImageName = "default.jpg";

    private static readonly TimeSpan StartupDelay = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrphanedUploadCleanupService> _logger;

    public OrphanedUploadCleanupService(
        IServiceScopeFactory scopeFactory,
        IWebHostEnvironment environment,
        IConfiguration configuration,
        ILogger<OrphanedUploadCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _environment = environment;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!(_configuration.GetValue<bool?>("Uploads:CleanupEnabled") ?? true))
        {
            return;
        }

        var interval = TimeSpan.FromHours(
            Math.Max(1, _configuration.GetValue<int?>("Uploads:CleanupIntervalHours") ?? 24));

        var minAge = TimeSpan.FromHours(
            Math.Max(1, _configuration.GetValue<int?>("Uploads:OrphanMinAgeHours") ?? 24));

        try
        {
            await Task.Delay(StartupDelay, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanAsync(minAge, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Orphaned upload cleanup failed.");
                }

                await Task.Delay(interval, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // application is shutting down
        }
    }

    private async Task CleanAsync(
        TimeSpan minAge,
        CancellationToken cancellationToken)
    {
        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            return;
        }

        var folder = Path.Combine(
            webRoot,
            FileUploadLimits.UploadsRootFolder,
            NewsFolder);

        if (!Directory.Exists(folder))
        {
            return;
        }

        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDBContext>();

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var imagePaths = await context.NewsImages
            .AsNoTracking()
            .Select(i => i.ImagePath)
            .ToListAsync(cancellationToken);

        foreach (var path in imagePaths)
        {
            referenced.Add(Normalize(path));
        }

        var legacyPaths = await context.News
            .AsNoTracking()
            .Where(n => n.ImagePath != null)
            .Select(n => n.ImagePath!)
            .ToListAsync(cancellationToken);

        foreach (var path in legacyPaths)
        {
            referenced.Add(Normalize(path));
        }

        var threshold = DateTime.UtcNow - minAge;
        var deleted = 0;

        foreach (var file in Directory.EnumerateFiles(folder))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var name = Path.GetFileName(file);

            if (string.Equals(name, DefaultImageName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var relativePath =
                $"{FileUploadLimits.UploadsRootFolder}/{NewsFolder}/{name}";

            if (referenced.Contains(relativePath))
            {
                continue;
            }

            if (File.GetLastWriteTimeUtc(file) > threshold)
            {
                continue;
            }

            try
            {
                File.Delete(file);
                deleted++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not delete orphaned file {File}.", name);
            }
        }

        if (deleted > 0)
        {
            _logger.LogInformation(
                "Orphaned upload cleanup removed {Count} file(s).",
                deleted);
        }
    }

    private static string Normalize(string path)
        => path.Trim().Replace('\\', '/').TrimStart('/');
}
