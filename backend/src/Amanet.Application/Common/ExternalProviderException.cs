namespace Amanet.Application.Common;

public sealed class ExternalProviderException(string capability, Exception innerException)
    : Exception($"The {capability} provider failed to complete the request.", innerException);
