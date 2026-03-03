using RouteSimulator.Results;
using RouteSimulator.ValueObjects;

namespace RouteSimulator.RouteParts;

public class Station : IRoutePart
{
    private readonly SpeedLimit _speedLimit;
    private readonly Time _delay;

    public Station(SpeedLimit speedLimit, Time delay)
    {
        _speedLimit = speedLimit;
        _delay = delay;
    }

    public bool TryStopTrain(Train train)
    {
        if (train.Speed > _speedLimit.Value)
        {
            return false;
        }

        return true;
    }

    public TraverseResult Traverse(Train train)
    {
        if (!TryStopTrain(train))
        {
            return new TraverseResult.Failure();
        }

        return new TraverseResult.Success(_delay.Value);
    }
}