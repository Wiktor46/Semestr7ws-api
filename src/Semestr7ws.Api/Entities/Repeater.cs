namespace Semestr7ws.Api.Entities;

public class Repeater
{
    public int Id { get; set; }
    public string Callsign { get; set; } = string.Empty; // np. SR5WA
    public int Region { get; set; } // Okręg 1-9
    public string Mode { get; set; } = string.Empty; // FM, DMR, DSTAR, C4FM
    public string? Network { get; set; } // "", fmlink, fmpoland, echolink, sqlink, minilink
    public string Band { get; set; } = string.Empty; // 10, 6, 2, 70c, 23c
    public double RxFrequency { get; set; } // w MHz, np. 438.450
    public double TxFrequency { get; set; } // w MHz, np. 430.850
    public double? CtcssRx { get; set; } // np. 94.8
    public double? CtcssTx { get; set; } // np. 94.8
    public int Power { get; set; } // 1-15 W
    public string Status { get; set; } = "aktywny"; // aktywny, nieaktywny, testowany
    public string Qth { get; set; } = string.Empty; // np. Warszawa PKiN / KO02ne
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; } // Wysokość n.p.m. [m] (np. 1362 dla Szrenicy)
    public double? HeightAgl { get; set; } // Wysokość anteny nad poziomem gruntu [m] (np. 6)
    public DateTime? LicenseExpirationDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public List<RepeaterQso> Qsos { get; set; } = new();
    public List<RepeaterRating> Ratings { get; set; } = new();
}
