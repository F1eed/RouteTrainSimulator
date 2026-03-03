using RouteSimulator.Results;

namespace RouteSimulator.RouteParts;

public interface IRoutePart
{
    TraverseResult Traverse(Train train);
}