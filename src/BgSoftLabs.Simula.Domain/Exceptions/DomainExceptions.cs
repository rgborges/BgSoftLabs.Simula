namespace BgSoftLabs.Simula.Domain.Exceptions;

public class InsufficientCreditsException : Exception
{
    public InsufficientCreditsException()
        : base("Insufficient credits. Please purchase more credits to continue using the API.") { }
}

public class InvalidApiKeyException : Exception
{
    public InvalidApiKeyException()
        : base("The provided API key is invalid or inactive.") { }
}

public class ApiKeyExpiredException : Exception
{
    public ApiKeyExpiredException()
        : base("The provided API key has expired.") { }
}
