namespace SGM.WebApp.Options;

public record EmailSenderOptions
{
    public required string SenderMail { get; init; }
    public required string SenderName { get; init; }
    public required string ApiKey { get; init; }
}
