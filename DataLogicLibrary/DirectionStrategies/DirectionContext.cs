using DataLogicLibrary.DirectionStrategies.Interfaces;
using DataLogicLibrary.DTO;

namespace DataLogicLibrary.DirectionStrategies;

public class DirectionContext : IDirectionContext
{
    private IDirectionStrategy? _strategy;

    public void SetStrategy(IDirectionStrategy strategy)
    {
        _strategy = strategy;
    }

    public StatusDTO ExecuteStrategy(StatusDTO currentStatus)
    {
        if (_strategy == null) throw new InvalidOperationException("Strategy has not been set correctly.");
        return _strategy.Execute(currentStatus);
    }

}
