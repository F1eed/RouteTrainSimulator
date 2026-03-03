using RouteSimulator.Results;
using RouteSimulator.ValueObjects;

namespace RouteSimulator.RouteParts;

public class MagneticLines : IRoutePart
{
    private readonly Distance _distance;

    public MagneticLines(Distance distance)
    {
        _distance = distance;
    }

    public TraverseResult Traverse(Train train)
    {
        if (train.CalculateTravelTime(_distance) is CalculateTravelTimeResult.Success success)
        {
            return new TraverseResult.Success(success.Time);
        }

        return new TraverseResult.Failure();
    }
}