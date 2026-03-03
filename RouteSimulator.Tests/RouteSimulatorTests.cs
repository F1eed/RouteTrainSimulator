using RouteSimulator.Results;
using RouteSimulator.RouteParts;
using RouteSimulator.ValueObjects;

namespace RouteSimulator.Tests;

using Xunit;

public class RouteTests
{
    [Fact]
    public void TraverseRoute_Should_ReturnSuccess_When_TwoTypesMagneticLines()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(10000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 10000),
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(100));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnFailure_When_MagneticForceLinesApplyMoreForceThanPossible()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(10000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 100000),
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(100));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnSuccess_When_TwoTypesMagneticLinesAndStation()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(10000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 10000),
            new MagneticLines(new Distance(10)),
            new Station(new SpeedLimit(10), new Time(new TimeSpan(0, 3, 0))),
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(100));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnSuccess_When_MagneticForceLinesApplyForceMoreThanStationSupports()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(100000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 100000),
            new Station(new SpeedLimit(10), new Time(new TimeSpan(0, 3, 0))),
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(100));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnFailure_When_MagneticForceLinesApplyForceThatStationSupportButMoreThanPossible()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(100000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 100000),
            new MagneticLines(new Distance(10)),
            new Station(new SpeedLimit(100), new Time(new TimeSpan(0, 3, 0))),
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(10));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnSuccess_When_MagneticLinesApplyForceThatSupportStationAndLessThanPossible()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(100000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(5), 100000),
            new MagneticLines(new Distance(10)),
            new MagneticForceLines(new Distance(6), -10000),
            new Station(new SpeedLimit(90), new Time(new TimeSpan(0, 3, 0))),
            new MagneticLines(new Distance(10)),
            new MagneticForceLines(new Distance(5), 100000),
            new MagneticLines(new Distance(10)),
            new MagneticForceLines(new Distance(3), -10000),
        };

        var route = new Route(parts, new SpeedLimit(180));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnFailure_When_SimpleMagneticLines()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(100000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticLines(new Distance(10)),
        };

        var route = new Route(parts, new SpeedLimit(180));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void TraverseRoute_Should_ReturnFailure_When_MagneticForceLinesApplyForceYAndMinus2YAtTheSameDistance()
    {
        // Arrange
        var train = new Train(new Mass(1000), new MaxAllowedForce(100000), new Time(new TimeSpan(0, 0, 0, 0, 1)));

        var parts = new List<IRoutePart>
        {
            new MagneticForceLines(new Distance(10), 50000),
            new MagneticForceLines(new Distance(10), -100000),
        };

        var route = new Route(parts, new SpeedLimit(180));

        // Act
        RouteResult result = route.TraverseRoute(train);

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }
}
