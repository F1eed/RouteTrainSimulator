namespace RouteSimulator.ValueObjects;

public struct Time
{
    public Time(TimeSpan value)
    {
        if (value < TimeSpan.Zero)
        {
            throw new ArgumentException("Value cannot be negative", nameof(value));
        }

        Value = value;
    }

    public TimeSpan Value { get; }
}