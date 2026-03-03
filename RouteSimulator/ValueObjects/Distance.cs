namespace RouteSimulator.ValueObjects;

public struct Distance
{
    public Distance(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative", nameof(value));
        }

        Value = value;
    }

    public double Value { get; }
}