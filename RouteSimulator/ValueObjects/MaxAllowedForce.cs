namespace RouteSimulator.ValueObjects;

public struct MaxAllowedForce
{
    public MaxAllowedForce(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative", nameof(value));
        }

        Value = value;
    }

    public double Value { get; }
}