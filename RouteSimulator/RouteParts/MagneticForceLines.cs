using RouteSimulator.Results;
using RouteSimulator.ValueObjects;

namespace RouteSimulator.RouteParts;

public class MagneticForceLines : IRoutePart
{
    private readonly Distance _distance;

    private readonly double _force;

    public MagneticForceLines(Distance distance, double force)
    {
        _distance = distance;
        _force = force;
    }

    public TraverseResult Traverse(Train train)
    {
        if (!train.TryApplyForce(_force))
        {
            return new TraverseResult.Failure();
        }

        CalculateTravelTimeResult calculateTravelTimeResult = train.CalculateTravelTime(_distance);

        if (calculateTravelTimeResult is not CalculateTravelTimeResult.Success success)
        {
            return new TraverseResult.Failure();
        }

        if (!train.TryApplyForce(0))
        {
            return new TraverseResult.Failure();
        }

        return new TraverseResult.Success(success.Time);
    }
}