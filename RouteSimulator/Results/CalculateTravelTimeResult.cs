namespace RouteSimulator.Results;

public abstract record CalculateTravelTimeResult
{
    private CalculateTravelTimeResult() { }

    public sealed record Success(TimeSpan Time) : CalculateTravelTimeResult;

    public sealed record Failure : CalculateTravelTimeResult;
}
