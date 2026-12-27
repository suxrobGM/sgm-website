using Resend;
using SGM.WebApp.Components;
using SGM.WebApp.Data.HardPower;
using SGM.WebApp.Endpoints;
using SGM.WebApp.Options;
using SGM.WebApp.Services;

namespace SGM.WebApp;

internal static class Setup
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<EmailSenderOptions>().BindConfiguration("EmailConfig");
        builder.Services.AddOptions<GoogleRecaptchaOptions>().BindConfiguration("GoogleRecaptcha");
        builder.Services.AddOptions<FreeKassaOptions>().BindConfiguration("FreeKassa");

        builder.Services.AddResend(builder.Configuration["EmailConfig:ApiKey"]!);
        builder.Services.AddScoped<IEmailSender, EmailSender>();
        builder.Services.AddSingleton<ICaptchaService, RecaptchaEnterpriseService>();
        builder.Services.AddHttpClient<IFreeKassaService, FreeKassaService>();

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

        app.MapStaticAssets();
        app.MapFreeKassa();
        app.MapMethods($"/{GameSite.Discord}", [HttpMethods.Get, HttpMethods.Head], () => TypedResults.Redirect(GameSite.DiscordInvite));
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        return app;
    }
}
