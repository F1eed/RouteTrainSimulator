using RouteSimulator.Results;
using RouteSimulator.RouteParts;
using RouteSimulator.ValueObjects;

namespace RouteSimulator;

public sealed class Route
{
    private readonly IReadOnlyCollection<IRoutePart> _routeParts;
    private readonly SpeedLimit _speedLimit;

    public Route(IReadOnlyCollection<IRoutePart> routeParts, SpeedLimit speedLimit)
    {
        _routeParts = routeParts;
        _speedLimit = speedLimit;
    }

    public RouteResult TraverseRoute(Train train)
    {
        TimeSpan finalTime = TimeSpan.Zero;

        foreach (IRoutePart routePart in _routeParts)
        {
            TraverseResult canTraverse = routePart.Traverse(train);

            if (canTraverse is not TraverseResult.Success success)
            {
                return new RouteResult.Failure();
            }

            finalTime += success.Time;
        }

        if (train.Speed > _speedLimit.Value)
        {
            return new RouteResult.Failure();
        }

        var finalDelay = new Time(finalTime);

        return new RouteResult.Success(finalDelay);
    }
}