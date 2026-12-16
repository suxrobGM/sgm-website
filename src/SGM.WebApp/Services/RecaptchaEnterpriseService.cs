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

    // Created on first use, not in the constructor: the contact form is on the home pages, so a missing
    // key file would otherwise fail the whole page. PublicationOnly retries after a failure.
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

            // The token must be valid and issued for the contact form's action. Scores of 0.1-0.3 are likely bots.
            return response.TokenProperties.Valid &&
                   response.TokenProperties.Action == "contact" &&
                   response.RiskAnalysis.Score >= 0.5;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not verify the reCAPTCHA token");
            return false;
        }
    }
}
