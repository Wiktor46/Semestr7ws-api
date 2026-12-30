namespace Semestr7ws.Api.Entities;

public class FeedbackMessage
{
    public int Id { get; set; }
    public string UserCallsign { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
