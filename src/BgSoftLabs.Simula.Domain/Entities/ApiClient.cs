namespace BgSoftLabs.Simula.Domain.Entities;

public class ApiClient
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public int Credits { get; set; } = 0;
    public int FreemiumRequestsUsed { get; set; } = 0;
    public const int FreemiumRequestLimit = 100;

    public ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
    public ICollection<RequestLog> RequestLogs { get; set; } = new List<RequestLog>();
}
