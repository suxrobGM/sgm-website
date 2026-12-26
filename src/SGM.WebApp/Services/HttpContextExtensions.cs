using Microsoft.AspNetCore.Diagnostics;
using SGM.WebApp.Data.HardPower;

namespace SGM.WebApp.Services;

public static class HttpContextExtensions
{
    /// <summary>Whether the visitor asked for a page of Hard Power, also for one that doesn't exist.</summary>
    public static bool IsHardPower(this HttpContext context)
    {
        var missing = context.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        var path = missing is null ? context.Request.Path : new PathString(missing);
        return path.StartsWithSegments($"/{GameSite.Home}");
    }
}
