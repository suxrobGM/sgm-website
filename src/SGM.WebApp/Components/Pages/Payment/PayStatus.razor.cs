using Microsoft.AspNetCore.Components;
using SGM.WebApp.Data;

namespace SGM.WebApp.Components.Pages.Payment;

public partial class PayStatus
{
    [SupplyParameterFromQuery(Name = "status")] public string? Status { get; set; }
    [SupplyParameterFromQuery(Name = "us_ret")] public string? Ret { get; set; }

    private bool IsSuccess => string.Equals(Status, "success", StringComparison.OrdinalIgnoreCase);

    private string returnUrl = SiteLinks.Root;
    private string returnLabel = "Back to suxrobgm.net";

    // Open-redirect guard: only follow https links to our own domains.
    protected override void OnParametersSet()
    {
        if (!Uri.TryCreate(Ret, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            return;
        }

        if (IsHost(uri, "meat.gg"))
        {
            returnUrl = uri.ToString();
            returnLabel = "Back to meat.gg";
        }
        else if (IsHost(uri, "suxrobgm.net"))
        {
            returnUrl = uri.ToString();
        }
    }

    // Matches the apex host and any subdomain (".meat.gg" suffix), but not "notmeat.gg".
    private static bool IsHost(Uri uri, string host) =>
        $".{uri.Host}".EndsWith($".{host}", StringComparison.OrdinalIgnoreCase);
}
