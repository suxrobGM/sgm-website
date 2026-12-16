using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using SGM.WebApp.Options;
using SGM.WebApp.Services;

namespace SGM.WebApp.Components.Pages;

public abstract class HomePageBase : ComponentBase
{
    [Inject]
    protected IOptions<GoogleRecaptchaOptions> RecaptchaOptions { get; set; } = null!;

    [Inject]
    protected StaticAssetVersion AssetVersion { get; set; } = null!;

    protected string CaptchaSiteKey => RecaptchaOptions.Value.SiteKey;
}
