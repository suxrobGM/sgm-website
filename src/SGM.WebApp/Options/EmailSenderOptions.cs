namespace SGM.WebApp.Options;

/// <summary>The <c>EmailConfig</c> section. Its <c>ApiKey</c> goes to the Resend client in <see cref="Setup"/>.</summary>
public record EmailSenderOptions
{
    public required string SenderMail { get; init; }
    public required string SenderName { get; init; }
}
