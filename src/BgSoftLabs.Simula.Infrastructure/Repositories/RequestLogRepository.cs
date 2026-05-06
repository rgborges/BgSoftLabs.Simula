using BgSoftLabs.Simula.Domain.Entities;
using BgSoftLabs.Simula.Domain.Interfaces;
using BgSoftLabs.Simula.Infrastructure.Data;

namespace BgSoftLabs.Simula.Infrastructure.Repositories;

public class RequestLogRepository : IRequestLogRepository
{
    private readonly SimulaDbContext _db;

    public RequestLogRepository(SimulaDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(RequestLog log, CancellationToken ct = default)
        => await _db.RequestLogs.AddAsync(log, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);
}
