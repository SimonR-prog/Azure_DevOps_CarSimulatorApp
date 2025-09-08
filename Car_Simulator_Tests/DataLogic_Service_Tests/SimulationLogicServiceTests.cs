using DataLogicLibrary.DirectionStrategies;
using DataLogicLibrary.DTO;
using DataLogicLibrary.Infrastructure.Enums;
using DataLogicLibrary.Services;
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

    #region NORTH
    [Fact]
    public void North_Forward_ShouldReturn_SameDirection()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 3;
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void North_Left_ShouldReturn_West()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Left,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 1;
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void North_Right_ShouldReturn_East()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Right,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 2;
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void North_Reverse_ShouldReturn_South()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 4;
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    #endregion

    #region EAST

    [Fact]
    public void East_Forward_ShouldReturn_SameDirection()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.East,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 3;
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void East_Left_ShouldReturn_North()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.East,
            MovementAction = MovementAction.Left,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 1;
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void East_Right_ShouldReturn_South()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.East,
            MovementAction = MovementAction.Right,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 2;
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void East_Reverse_ShouldReturn_West()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.East,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 4;
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    #endregion

    #region SOUTH
    [Fact]
    public void South_Forward_ShouldReturn_SameDirection()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.South,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 3;
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void South_Left_ShouldReturn_East()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.South,
            MovementAction = MovementAction.Left,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 1;
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void South_Right_ShouldReturn_West()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.South,
            MovementAction = MovementAction.Right,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 2;
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void South_Reverse_ShouldReturn_North()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.South,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 4;
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    #endregion

    #region WEST
    [Fact]
    public void West_Forward_ShouldReturn_SameDirection()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 3;
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void West_Left_ShouldReturn_South()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Left,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 1;
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void West_Right_ShouldReturn_North()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Right,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 2;
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }

    [Fact]
    public void West_Reverse_ShouldReturn_East()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = 4;
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
    }
    #endregion


    #region FUEL

    [Fact]
    public void Refuel_ShouldReturn_FullFuel()
    {
        //Arrange 
        var status = new StatusDTO
        {
            EnergyValue = 20,
            GasValue = 10
        };
        var userInput = 6;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.GasValue == 20);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Driving_ShouldReturn_LessFuel(int userInput)
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
        };

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.GasValue < 20);
    }

    [Fact]
    public void ZeroFuel_ShouldReturn_ZeroFuel()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 0
        };
        var userInput = 3;
        var expectedGas = 0;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.GasValue == expectedGas);
        Assert.False(result.GasValue < expectedGas);
    }

    [Theory]
    [InlineData(1, CardinalDirection.North)]
    [InlineData(2, CardinalDirection.North)]
    [InlineData(3, CardinalDirection.North)]
    [InlineData(4, CardinalDirection.North)]
    [InlineData(1, CardinalDirection.South)]
    [InlineData(2, CardinalDirection.South)]
    [InlineData(3, CardinalDirection.South)]
    [InlineData(4, CardinalDirection.South)]
    [InlineData(1, CardinalDirection.East)]
    [InlineData(2, CardinalDirection.East)]
    [InlineData(3, CardinalDirection.East)]
    [InlineData(4, CardinalDirection.East)]
    [InlineData(1, CardinalDirection.West)]
    [InlineData(2, CardinalDirection.West)]
    [InlineData(3, CardinalDirection.West)]
    [InlineData(4, CardinalDirection.West)]
    public void EmptyFuel_ShouldReturn_SameDirection(int userInput, CardinalDirection startingDirection)
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = startingDirection,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 0
        };

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.GasValue == 0);
        Assert.Equal(result.CardinalDirection, status.CardinalDirection);
    }

    #endregion

    #region ENERGY

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(6)]
    public void DrivingAndFueling_ShouldReturn_LessEnergy(int userInput)
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            GasValue = 20
        };

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.EnergyValue < 20);
    }

    [Fact]
    public void Resting_ShouldReturn_FullEnergy()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 10,
            GasValue = 20
        };
        var userInput = 5;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.EnergyValue == 20);
    }

    [Fact]
    public void ZeroEnergy_ShouldReturn_ZeroEnergy()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 0,
            GasValue = 20
        };
        var userInput = 3;
        var expectedEnergy = 0;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.EnergyValue == expectedEnergy);
        Assert.False(result.EnergyValue < expectedEnergy);
    }

    #endregion
}

