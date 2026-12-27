using SGM.WebApp.Services;

namespace SGM.WebApp.Endpoints;

/// <summary>Receives FreeKassa payment notifications and relays them to meat.gg.</summary>
internal static class FreeKassaEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>FreeKassa resends until it gets "YES". The HTTP method is set in its dashboard.</summary>
        public void MapFreeKassa() =>
            // The signature is the protection here, not the origin of the request.
            endpoints.MapMethods("/api/freekassa/notify", [HttpMethods.Get, HttpMethods.Post], NotifyAsync).DisableAntiforgery();
    }

    private static async Task<IResult> NotifyAsync(HttpRequest request, IFreeKassaService freeKassa, ILogger<FreeKassaService> logger)
    {
        var form = request.HasFormContentType ? await request.ReadFormAsync() : null;

        var merchantId = Field("MERCHANT_ID");
        var amount = Field("AMOUNT");
        var orderId = Field("MERCHANT_ORDER_ID");
        var sign = Field("SIGN");
        var externalId = Field("intid");

        // A missing field reads as "" and fails the signature check.
        if (!freeKassa.VerifyNotification(merchantId, amount, orderId, sign))
        {
            return TypedResults.Text("NO");
        }

        // "gen-" orders come from /pay/new and have no meat.gg order. meat.gg ids are numeric.
        if (orderId.StartsWith("gen-", StringComparison.Ordinal))
        {
            logger.LogInformation("FreeKassa notify: generic link paid (order {Order})", orderId);
        }
        else if (!await freeKassa.RelayToMeatAsync(orderId, amount, externalId))
        {
            return TypedResults.Text("NO");
        }

        return TypedResults.Text("YES");

        // The posted form comes first, then the query string.
        string Field(string key) =>
            form is not null && form.TryGetValue(key, out var value) ? value.ToString() : request.Query[key].ToString();
    }
}
