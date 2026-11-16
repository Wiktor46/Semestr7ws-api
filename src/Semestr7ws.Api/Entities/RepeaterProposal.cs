namespace Semestr7ws.Api.Entities;

public class RepeaterProposal
{
    public int Id { get; set; }
    public string SubmittedByCallsign { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "oczekujące"; // oczekujące, zatwierdzone, odrzucone
    public string? ReviewNote { get; set; }
    public string? ReviewedByCallsign { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public string Callsign { get; set; } = string.Empty;
    public int Region { get; set; }
    public string Mode { get; set; } = string.Empty;
    public string? Network { get; set; }
    public string Band { get; set; } = string.Empty;
    public double RxFrequency { get; set; }
    public double TxFrequency { get; set; }
    public double? CtcssRx { get; set; }
    public double? CtcssTx { get; set; }
    public int Power { get; set; }
    public string RepeaterStatus { get; set; } = "testowany";
    public string Qth { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; } // Wysokość n.p.m. [m]
    public double? HeightAgl { get; set; } // Wysokość anteny nad poziomem gruntu [m]
    public DateTime? LicenseExpirationDate { get; set; }
    public string? Comment { get; set; }
}
