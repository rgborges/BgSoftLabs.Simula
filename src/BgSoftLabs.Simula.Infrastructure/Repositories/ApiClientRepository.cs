using BgSoftLabs.Simula.Domain.Entities;
using BgSoftLabs.Simula.Domain.Interfaces;
using BgSoftLabs.Simula.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BgSoftLabs.Simula.Infrastructure.Repositories;

public class ApiClientRepository : IApiClientRepository
{
    private readonly SimulaDbContext _db;

    public ApiClientRepository(SimulaDbContext db)
    {
        _db = db;
    }

    public async Task<ApiClient?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.ApiClients
            .Include(c => c.ApiKeys)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<ApiClient?> GetByApiKeyAsync(string apiKey, CancellationToken ct = default)
        => await _db.ApiClients
            .Include(c => c.ApiKeys)
            .FirstOrDefaultAsync(c => c.ApiKeys.Any(k => k.Key == apiKey && k.IsActive), ct);

    public async Task AddAsync(ApiClient client, CancellationToken ct = default)
        => await _db.ApiClients.AddAsync(client, ct);

    public Task UpdateAsync(ApiClient client, CancellationToken ct = default)
    {
        _db.ApiClients.Update(client);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);
}
