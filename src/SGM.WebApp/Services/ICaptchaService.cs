namespace SGM.WebApp.Services;

public interface ICaptchaService
{
    /// <summary>Returns false instead of throwing when the check itself fails.</summary>
    Task<bool> VerifyCaptchaAsync(string? token);
}
