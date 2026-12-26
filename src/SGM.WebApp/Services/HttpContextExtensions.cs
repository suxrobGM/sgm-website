using Microsoft.AspNetCore.Diagnostics;
using SGM.WebApp.Data.HardPower;

namespace SGM.WebApp.Services;

public static class HttpContextExtensions
{
    /// <summary>The path in the address bar, also for a page that doesn't exist.</summary>
    public static PathString RequestedPath(this HttpContext context) =>
        context.Features.Get<IStatusCodeReExecuteFeature>() is { } missing ? new PathString(missing.OriginalPath) : context.Request.Path;

    /// <summary>Whether the visitor asked for a page of Hard Power, also for one that doesn't exist.</summary>
    public static bool IsHardPower(this HttpContext context) => context.RequestedPath().StartsWithSegments($"/{GameSite.Home}");
}
