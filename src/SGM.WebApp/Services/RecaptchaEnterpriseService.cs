using Google.Apis.Auth.OAuth2;
using Google.Cloud.RecaptchaEnterprise.V1;
using Microsoft.Extensions.Options;
using SGM.WebApp.Options;
using Event = Google.Cloud.RecaptchaEnterprise.V1.Event;

namespace SGM.WebApp.Services;

public sealed class RecaptchaEnterpriseService(
    IOptions<GoogleRecaptchaOptions> options,
    ILogger<RecaptchaEnterpriseService> logger) : ICaptchaService
{
    private readonly GoogleRecaptchaOptions _options = options.Value;

    // Lazy so that a missing key file fails the form, not the page. PublicationOnly retries after a failure.
    private readonly Lazy<RecaptchaEnterpriseServiceClient> _client = new(
        () => new RecaptchaEnterpriseServiceClientBuilder
        {
            Credential = CredentialFactory.FromFile<ServiceAccountCredential>(options.Value.KeyPath)
                .ToGoogleCredential()
        }.Build(),
        LazyThreadSafetyMode.PublicationOnly);

    public async Task<bool> VerifyCaptchaAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        try
        {
            var response = await _client.Value.CreateAssessmentAsync(new CreateAssessmentRequest
            {
                Parent = $"projects/{_options.ProjectId}",
                Assessment = new Assessment { Event = new Event { SiteKey = _options.SiteKey, Token = token } }
            });

            // Scores of 0.1-0.3 are likely bots.
            var tokenProperties = response.TokenProperties;
            var score = response.RiskAnalysis?.Score ?? 0;
            var passed = tokenProperties.Valid && tokenProperties.Action == "contact" && score >= 0.5;

            if (!passed)
            {
                logger.LogWarning(
                    "reCAPTCHA rejected a message: valid {Valid} ({InvalidReason}), action '{Action}', score {Score}",
                    tokenProperties.Valid, tokenProperties.InvalidReason, tokenProperties.Action, score);
            }

            return passed;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not verify the reCAPTCHA token");
            return false;
        }
    }
}
