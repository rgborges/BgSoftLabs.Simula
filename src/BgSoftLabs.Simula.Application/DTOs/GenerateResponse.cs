namespace BgSoftLabs.Simula.Application.DTOs;

public class GenerateResponse<T>
{
    public int TotalGenerated { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public IReadOnlyList<T> Data { get; set; } = [];
}
