using BgSoftLabs.Simula.Domain.Entities;

namespace BgSoftLabs.Simula.Application.Interfaces;

public interface IUsageService
{
    Task<ApiClient> ValidateAndConsumeAsync(string apiKey, CancellationToken ct = default);
}
