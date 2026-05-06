using BgSoftLabs.Simula.Domain.Entities;

namespace BgSoftLabs.Simula.Domain.Interfaces;

public interface IRequestLogRepository
{
    Task AddAsync(RequestLog log, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
