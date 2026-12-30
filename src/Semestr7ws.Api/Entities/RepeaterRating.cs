namespace Semestr7ws.Api.Entities;

public class RepeaterRating
{
    public int Id { get; set; }
    public int RepeaterId { get; set; }
    public Repeater? Repeater { get; set; }

    public string UserCallsign { get; set; } = string.Empty;
    public bool IsPositive { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
