using BgSoftLabs.Simula.Application.Services;
using BgSoftLabs.Simula.Domain.Entities;
using BgSoftLabs.Simula.Domain.Exceptions;
using BgSoftLabs.Simula.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace BgSoftLabs.Simula.UnitTests.Services;

public class UsageServiceTests
{
    private readonly Mock<IApiClientRepository> _repoMock = new();
    private readonly UsageService _service;

    public UsageServiceTests()
    {
        _service = new UsageService(_repoMock.Object);
    }

    private static ApiClient CreateClient(int freemiumUsed = 0, int credits = 0, bool isActive = true)
    {
        var client = new ApiClient
        {
            Id = Guid.NewGuid(),
            Name = "Test Client",
            Email = "test@example.com",
            IsActive = isActive,
            FreemiumRequestsUsed = freemiumUsed,
            Credits = credits
        };
        client.ApiKeys.Add(new ApiKey
        {
            Id = Guid.NewGuid(),
            Key = "valid-key-123",
            ClientId = client.Id,
            Client = client,
            IsActive = true
        });
        return client;
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithValidKeyAndFreemiumAvailable_ShouldIncrementFreemiumCount()
    {
        var client = CreateClient(freemiumUsed: 0);
        _repoMock.Setup(r => r.GetByApiKeyAsync("valid-key-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var result = await _service.ValidateAndConsumeAsync("valid-key-123");

        result.FreemiumRequestsUsed.Should().Be(1);
        _repoMock.Verify(r => r.UpdateAsync(client, It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithFreemiumExhaustedAndCreditsAvailable_ShouldDecrementCredit()
    {
        var client = CreateClient(freemiumUsed: 100, credits: 10);
        _repoMock.Setup(r => r.GetByApiKeyAsync("valid-key-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var result = await _service.ValidateAndConsumeAsync("valid-key-123");

        result.Credits.Should().Be(9);
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithNoKeyFound_ShouldThrowInvalidApiKeyException()
    {
        _repoMock.Setup(r => r.GetByApiKeyAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApiClient?)null);

        var act = async () => await _service.ValidateAndConsumeAsync("bad-key");

        await act.Should().ThrowAsync<InvalidApiKeyException>();
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithInactiveClient_ShouldThrowInvalidApiKeyException()
    {
        var client = CreateClient(isActive: false);
        _repoMock.Setup(r => r.GetByApiKeyAsync("valid-key-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var act = async () => await _service.ValidateAndConsumeAsync("valid-key-123");

        await act.Should().ThrowAsync<InvalidApiKeyException>();
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithFreemiumExhaustedAndNoCredits_ShouldThrowInsufficientCreditsException()
    {
        var client = CreateClient(freemiumUsed: 100, credits: 0);
        _repoMock.Setup(r => r.GetByApiKeyAsync("valid-key-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var act = async () => await _service.ValidateAndConsumeAsync("valid-key-123");

        await act.Should().ThrowAsync<InsufficientCreditsException>();
    }

    [Fact]
    public async Task ValidateAndConsumeAsync_WithExpiredKey_ShouldThrowApiKeyExpiredException()
    {
        var client = new ApiClient
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Email = "test@test.com",
            IsActive = true,
            FreemiumRequestsUsed = 0
        };
        client.ApiKeys.Add(new ApiKey
        {
            Id = Guid.NewGuid(),
            Key = "expired-key",
            ClientId = client.Id,
            Client = client,
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(-1)
        });
        _repoMock.Setup(r => r.GetByApiKeyAsync("expired-key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var act = async () => await _service.ValidateAndConsumeAsync("expired-key");

        await act.Should().ThrowAsync<ApiKeyExpiredException>();
    }
}
