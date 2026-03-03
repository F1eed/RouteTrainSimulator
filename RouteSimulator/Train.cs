using RouteSimulator.Results;
using RouteSimulator.ValueObjects;

namespace RouteSimulator;

public sealed class Train
{
    private readonly Mass _mass;
    private readonly MaxAllowedForce _maxAllowedForce;
    private readonly Time _accuracy;
    private double _acceleration;

    public double Speed { get; private set; }

    public Train(Mass mass, MaxAllowedForce maxAllowedForce, Time accuracy)
    {
        _mass = mass;
        Speed = 0;
        _acceleration = 0;
        _maxAllowedForce = maxAllowedForce;
        _accuracy = accuracy;
    }

    public CalculateTravelTimeResult CalculateTravelTime(Distance distance)
    {
        TimeSpan result = TimeSpan.Zero;
        double remainingDistance = distance.Value;

        while (remainingDistance > 0)
        {
            Speed += _acceleration * _accuracy.Value.TotalSeconds;
            double traveledDistance = Speed * _accuracy.Value.TotalSeconds;
            remainingDistance -= traveledDistance;
            result += _accuracy.Value;

            if (Speed <= 0 && _acceleration <= 0 && remainingDistance > 0)
            {
                return new CalculateTravelTimeResult.Failure();
            }
        }

        return new CalculateTravelTimeResult.Success(result);
    }

    public bool TryApplyForce(double force)
    {
        if (Math.Abs(force) > _maxAllowedForce.Value)
        {
            return false;
        }

        _acceleration = force / _mass.Value;

        return true;
    }
}