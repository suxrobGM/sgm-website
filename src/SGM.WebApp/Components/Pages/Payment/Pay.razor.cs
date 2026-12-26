using Microsoft.AspNetCore.Components;
using SGM.WebApp.Services;

namespace SGM.WebApp.Components.Pages.Payment;

public partial class Pay(IFreeKassaService freeKassa)
{
    [SupplyParameterFromQuery(Name = "order")] public string? Order { get; set; }
    [SupplyParameterFromQuery(Name = "amount")] public string? Amount { get; set; }
    [SupplyParameterFromQuery(Name = "currency")] public string? Currency { get; set; }
    [SupplyParameterFromQuery(Name = "desc")] public string? Desc { get; set; }
    [SupplyParameterFromQuery(Name = "ret")] public string? Ret { get; set; }
    [SupplyParameterFromQuery(Name = "sign")] public string? Sign { get; set; }

    /// <summary>Null when the link misses a value or has a wrong signature.</summary>
    private string? checkoutUrl;

    protected override void OnInitialized()
    {
        var missingParam = new[] { Order, Amount, Currency, Ret, Sign }.Any(string.IsNullOrEmpty);
        if (missingParam)
        {
            return;
        }

        if (freeKassa.VerifyProxyRedirect(Order!, Amount!, Currency!, Ret!, Sign!))
        {
            checkoutUrl = freeKassa.BuildCheckoutUrl(Order!, Amount!, Currency!, Ret!);
        }
    }
}
