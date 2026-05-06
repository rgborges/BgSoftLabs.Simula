using BgSoftLabs.Simula.Domain.Entities;

namespace BgSoftLabs.Simula.Domain.Interfaces;

public interface IApiClientRepository
{
    Task<ApiClient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiClient?> GetByApiKeyAsync(string apiKey, CancellationToken ct = default);
    Task AddAsync(ApiClient client, CancellationToken ct = default);
    Task UpdateAsync(ApiClient client, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
