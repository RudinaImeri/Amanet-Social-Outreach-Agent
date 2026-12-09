namespace Amanet.Application.Common;

public sealed class CapabilityNotConfiguredException(string capability)
    : Exception($"{capability} is not configured. No external request was made.");
