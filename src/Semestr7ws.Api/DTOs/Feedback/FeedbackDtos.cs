using System.ComponentModel.DataAnnotations;

namespace Semestr7ws.Api.DTOs.Feedback;

public class CreateFeedbackDto
{
    [EmailAddress(ErrorMessage = "Nieprawidłowy adres e-mail.")]
    [MaxLength(150)]
    public string? ContactEmail { get; set; }

    [Required(ErrorMessage = "Temat jest wymagany.")]
    [MaxLength(120)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treść wiadomości jest wymagana.")]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
}

public class FeedbackDto
{
    public int Id { get; set; }
    public string UserCallsign { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
