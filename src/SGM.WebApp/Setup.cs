using SGM.WebApp.Components;
using SGM.WebApp.Data.HardPower;
using SGM.WebApp.Options;
using SGM.WebApp.Services;

namespace SGM.WebApp;

internal static class Setup
{
    private static readonly HashSet<string> RevalidatedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".css", ".js" };

    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<EmailSenderOptions>().BindConfiguration("EmailConfig");
        builder.Services.AddOptions<GoogleRecaptchaOptions>().BindConfiguration("GoogleRecaptcha");
        builder.Services.AddOptions<FreeKassaOptions>().BindConfiguration("FreeKassa");

        builder.Services.AddScoped<IEmailSender, EmailSender>();
        builder.Services.AddSingleton<ICaptchaService, RecaptchaEnterpriseService>();
        builder.Services.AddHttpClient<IFreeKassaService, FreeKassaService>();
        builder.Services.AddSingleton<StaticAssetVersion>();

        builder.Services.AddControllers();
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        // Empty 404s (unknown URLs) re-run the pipeline as /not-found.
        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = ctx =>
            {
                // A versioned URL changes with the file; everything else must be revalidated.
                if (ctx.Context.Request.Query.ContainsKey(StaticAssetVersion.QueryKey))
                {
                    ctx.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
                }
                else if (RevalidatedExtensions.Contains(Path.GetExtension(ctx.File.Name)))
                {
                    ctx.Context.Response.Headers.CacheControl = "no-cache, must-revalidate";
                }
            },
        });

        // Pages are mapped for GET only. The server leaves the body out of the answer to a HEAD request.
        app.Use((context, next) =>
        {
            if (HttpMethods.IsHead(context.Request.Method) && !context.Request.Path.StartsWithSegments("/api"))
            {
                context.Request.Method = HttpMethods.Get;
            }

            return next(context);
        });

        app.UseRouting();
        app.UseAntiforgery();

        app.MapControllers();
        app.MapGet($"/{GameSite.Discord}", () => Results.Redirect(GameSite.DiscordInvite));
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        return app;
    }
}
