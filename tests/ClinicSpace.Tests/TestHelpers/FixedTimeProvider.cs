namespace ClinicSpace.Tests.TestHelpers;

// A clock that always returns the same time, so "start must be in the future" is testable
public sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _now;
    public FixedTimeProvider(DateTimeOffset now) => _now = now;
    public override DateTimeOffset GetUtcNow() => _now;
}