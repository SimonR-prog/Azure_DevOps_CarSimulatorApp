using DataLogicLibrary.DirectionStrategies;
using DataLogicLibrary.DTO;
using DataLogicLibrary.Infrastructure.Enums;
using DataLogicLibrary.Services;
using System.Security.Cryptography.X509Certificates;
using static DataLogicLibrary.Services.SimulationLogicService;

namespace Car_Simulator_Tests.DataLogic_Service_Tests;

public class SimulationLogicServiceTests
{
    private SimulationLogicService _sut;
    private DirectionContext directionContext;
    private DirectionStrategyResolver directionStrategyResolver;

    public SimulationLogicServiceTests()
    {
        directionContext = new DirectionContext();
        directionStrategyResolver = movementAction =>
        {
            switch (movementAction)
            {
                case MovementAction.Left:
                    return new TurnLeftStrategy();
                case MovementAction.Right:
                    return new TurnRightStrategy();
                case MovementAction.Forward:
                    return new DriveForwardStrategy();
                case MovementAction.Backward:
                    return new ReverseStrategy();
                default:
                    throw new KeyNotFoundException();
            }
        };
        _sut = new SimulationLogicService(directionContext, directionStrategyResolver);
    }



    




}

