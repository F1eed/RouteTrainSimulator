namespace RouteSimulator.Results;

public abstract record TraverseResult
{
    private TraverseResult() { }

    public sealed record Success(TimeSpan Time) : TraverseResult;

    public sealed record Failure : TraverseResult;
}