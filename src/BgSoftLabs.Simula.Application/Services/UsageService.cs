using BgSoftLabs.Simula.Application.Interfaces;
using BgSoftLabs.Simula.Domain.Entities;
using BgSoftLabs.Simula.Domain.Exceptions;
using BgSoftLabs.Simula.Domain.Interfaces;

namespace BgSoftLabs.Simula.Application.Services;

public class UsageService : IUsageService
{
    private readonly IApiClientRepository _clientRepository;

    public UsageService(IApiClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<ApiClient> ValidateAndConsumeAsync(string apiKey, CancellationToken ct = default)
    {
        var client = await _clientRepository.GetByApiKeyAsync(apiKey, ct)
            ?? throw new InvalidApiKeyException();

        var key = client.ApiKeys.FirstOrDefault(k => k.Key == apiKey && k.IsActive)
            ?? throw new InvalidApiKeyException();

        if (key.ExpiresAt.HasValue && key.ExpiresAt.Value < DateTime.UtcNow)
            throw new ApiKeyExpiredException();

        if (!client.IsActive)
            throw new InvalidApiKeyException();

        var isFreemium = client.FreemiumRequestsUsed < ApiClient.FreemiumRequestLimit;

        if (!isFreemium && client.Credits <= 0)
            throw new InsufficientCreditsException();

        if (isFreemium)
        {
            client.FreemiumRequestsUsed++;
        }
        else
        {
            client.Credits--;
        }

        await _clientRepository.UpdateAsync(client, ct);
        await _clientRepository.SaveChangesAsync(ct);

        return client;
    }
}
