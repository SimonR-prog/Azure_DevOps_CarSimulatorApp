using DataLogicLibrary.DirectionStrategies.Interfaces;
using DataLogicLibrary.DTO;
using DataLogicLibrary.Infrastructure.Enums;
using DataLogicLibrary.Services.Interfaces;

namespace DataLogicLibrary.Services;

public class SimulationLogicService : ISimulationLogicService
{
    public delegate IDirectionStrategy DirectionStrategyResolver(MovementAction movementAction);

    public SimulationLogicService(IDirectionContext directionContext, DirectionStrategyResolver directionStrategyResolver)
    {
        _directionContext = directionContext;
        _turnLeftStrategy = directionStrategyResolver(MovementAction.Left);
        _turnRightStrategy = directionStrategyResolver(MovementAction.Right);
        _driveForwardStrategy = directionStrategyResolver(MovementAction.Forward);
        _reverseStrategy = directionStrategyResolver(MovementAction.Backward);
    }

    private readonly IDirectionContext _directionContext;
    private readonly IDirectionStrategy _turnLeftStrategy;
    private readonly IDirectionStrategy _turnRightStrategy;
    private readonly IDirectionStrategy _driveForwardStrategy;
    private readonly IDirectionStrategy _reverseStrategy;
    


    public StatusDTO PerformAction(string userInput, StatusDTO currentStatus)
    {
        switch (userInput)
        {
            case "left":
                _directionContext.SetStrategy(_turnLeftStrategy);
                break;

            case "right":
                _directionContext.SetStrategy(_turnRightStrategy);
                break;

            case "forward":
                _directionContext.SetStrategy(_driveForwardStrategy);
                break;

            case "reverse":
                _directionContext.SetStrategy(_reverseStrategy);
                break;

            case "rest":
                currentStatus.EnergyValue = 20;
                return currentStatus;

            case "refuel":
                currentStatus.GasValue = 20;
                return currentStatus;

        }

        currentStatus = _directionContext.ExecuteStrategy(currentStatus);
        return currentStatus;

    }

    public StatusDTO DecreaseStatusValues(string userInput, StatusDTO currentStatus)
    {

        Random random = new();
        int energyDecrease = random.Next(1, 6);
        int gasDecrease = random.Next(1, 6);

        currentStatus.EnergyValue -= energyDecrease;

        var driverIsRestingValue = "rest";

        if (userInput != driverIsRestingValue)
            currentStatus.GasValue -= gasDecrease;

        if (currentStatus.EnergyValue < 0)
            currentStatus.EnergyValue = 0;

        if (currentStatus.GasValue < 0)
            currentStatus.GasValue = 0;

        return currentStatus;

    }




}
