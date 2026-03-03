using RouteSimulator.ValueObjects;

namespace RouteSimulator.Results;

public abstract record RouteResult
{
    private RouteResult() { }

    public sealed record Success(Time Time) : RouteResult;

    public sealed record Failure : RouteResult;
}