using Microsoft.AspNetCore.Diagnostics;
using SGM.WebApp.Data.HardPower;

namespace SGM.WebApp.Services;

public static class HttpContextExtensions
{
    extension(HttpContext context)
    {
        /// <summary>The path in the address bar, also for a page that doesn't exist.</summary>
        public PathString RequestedPath =>
            context.Features.Get<IStatusCodeReExecuteFeature>() is { } missing ? new(missing.OriginalPath) : context.Request.Path;

        /// <summary>Whether the visitor asked for a page of Hard Power, also for one that doesn't exist.</summary>
        public bool IsHardPower => context.RequestedPath.StartsWithSegments($"/{GameSite.Home}");
    }
}
