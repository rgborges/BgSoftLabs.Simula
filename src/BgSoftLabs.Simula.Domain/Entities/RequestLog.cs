namespace BgSoftLabs.Simula.Domain.Entities;

public class RequestLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public ApiClient Client { get; set; } = null!;
    public string EntityType { get; set; } = string.Empty;
    public int RecordsGenerated { get; set; }
    public string Locale { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public bool WasFreemium { get; set; }
    public int CreditsConsumed { get; set; }
}
