namespace SGM.WebApp.Services;

/// <summary>Payment proxy between meat.gg and FreeKassa.</summary>
public interface IFreeKassaService
{
    /// <summary>HMAC signature of a payment link, shared with meat.gg.</summary>
    string SignProxyRedirect(string order, string amount, string currency, string ret);

    /// <summary>Takes the decoded query values, exactly as they were signed.</summary>
    bool VerifyProxyRedirect(string order, string amount, string currency, string ret, string sign);

    /// <summary>Constant-time check of the passphrase that unlocks the <c>/pay/new</c> link generator.</summary>
    bool IsAdminKeyValid(string? key);

    string BuildCheckoutUrl(string order, string amount, string currency, string returnUrl);

    bool VerifyNotification(string merchantId, string amount, string orderId, string sign);

    Task<bool> RelayToMeatAsync(string orderId, string amount, string externalId, CancellationToken ct = default);
}
