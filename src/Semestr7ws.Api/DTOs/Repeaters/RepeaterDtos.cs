using System.ComponentModel.DataAnnotations;

namespace Semestr7ws.Api.DTOs.Repeaters;

public class RepeaterDto
{
    public int Id { get; set; }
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
    public string Status { get; set; } = string.Empty;
    public string Qth { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; }
    public double? HeightAgl { get; set; }
    public DateTime? LicenseExpirationDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int QsoCount { get; set; }
}

public class CreateRepeaterDto
{
    [Required]
    [MaxLength(20)]
    public string Callsign { get; set; } = string.Empty;

    [Range(1, 9)]
    public int Region { get; set; }

    [Required]
    public string Mode { get; set; } = string.Empty; // FM, DMR, DSTAR, C4FM

    public string? Network { get; set; } // "", fmlink, fmpoland, echolink, sqlink, minilink

    [Required]
    public string Band { get; set; } = string.Empty; // 10, 6, 2, 70c, 23c

    [Range(1.0, 3000.0)]
    public double RxFrequency { get; set; }

    [Range(1.0, 3000.0)]
    public double TxFrequency { get; set; }

    public double? CtcssRx { get; set; }
    public double? CtcssTx { get; set; }

    [Range(1, 15)]
    public int Power { get; set; }

    public string Status { get; set; } = "aktywny"; // aktywny, nieaktywny, testowany

    [Required]
    public string Qth { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; }
    public double? HeightAgl { get; set; }
    public DateTime? LicenseExpirationDate { get; set; }
}

public class UpdateRepeaterDto : CreateRepeaterDto
{
}

public class ProposeRepeaterDto
{
    [Required]
    [MaxLength(20)]
    public string Callsign { get; set; } = string.Empty;

    [Range(1, 9)]
    public int Region { get; set; }

    [Required]
    public string Mode { get; set; } = string.Empty;

    public string? Network { get; set; }

    [Required]
    public string Band { get; set; } = string.Empty;

    public double RxFrequency { get; set; }
    public double TxFrequency { get; set; }

    public double? CtcssRx { get; set; }
    public double? CtcssTx { get; set; }

    [Range(1, 15)]
    public int Power { get; set; } = 5;

    public string RepeaterStatus { get; set; } = "testowany";

    [Required]
    public string Qth { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; }
    public double? HeightAgl { get; set; }
    public DateTime? LicenseExpirationDate { get; set; }
    public string? Comment { get; set; }
}

public class RepeaterProposalDto
{
    public int Id { get; set; }
    public string SubmittedByCallsign { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty; // oczekujące, zatwierdzone, odrzucone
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
    public string RepeaterStatus { get; set; } = string.Empty;
    public string Qth { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AltitudeMasl { get; set; }
    public double? HeightAgl { get; set; }
    public DateTime? LicenseExpirationDate { get; set; }
    public string? Comment { get; set; }
}

public class ReviewProposalDto
{
    [Required]
    public string Action { get; set; } = "approve"; // "approve" lub "reject"
    public string? Note { get; set; }
}

public class RepeaterFilterQueryDto
{
    public string? Band { get; set; } // 10, 6, 2, 70c, 23c
    public int? Region { get; set; } // 1-9
    public string? Mode { get; set; } // FM, DMR, DSTAR, C4FM
    public string? Network { get; set; } // fmlink, fmpoland etc.
    public string? Status { get; set; } // aktywny, nieaktywny, testowany
    public string? Search { get; set; } // Znak lub QTH
}

public class CreateQsoDto
{
    public string? ContactCallsign { get; set; }
    public DateTime ContactDate { get; set; } = DateTime.UtcNow;
    public string? RstSent { get; set; }
    public string? RstReceived { get; set; }
    public string? Mode { get; set; }
    public string? Notes { get; set; }
}

public class RepeaterQsoDto
{
    public int Id { get; set; }
    public int RepeaterId { get; set; }
    public string RepeaterCallsign { get; set; } = string.Empty;
    public string UserCallsign { get; set; } = string.Empty;
    public string? ContactCallsign { get; set; }
    public DateTime ContactDate { get; set; }
    public string? RstSent { get; set; }
    public string? RstReceived { get; set; }
    public string? Mode { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
