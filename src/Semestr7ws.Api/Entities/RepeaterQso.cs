namespace Semestr7ws.Api.Entities;

public class RepeaterQso
{
    public int Id { get; set; }
    public int RepeaterId { get; set; }
    public string UserCallsign { get; set; } = string.Empty;
    public string? ContactCallsign { get; set; } // Znak korespondenta (opcjonalny, np. "CQ" / konkretny znak)
    public string? Qth { get; set; } // QTH operatora podczas łączności
    public int? Readability { get; set; } // Raport czytelności 1-5
    public int? SignalStrength { get; set; } // Siła sygnału 1-9
    public DateTime ContactDate { get; set; } = DateTime.UtcNow;
    public string? RstSent { get; set; } // np. "59"
    public string? RstReceived { get; set; } // np. "59"
    public string? Mode { get; set; } // FM, DMR itp.
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Repeater? Repeater { get; set; }
}
