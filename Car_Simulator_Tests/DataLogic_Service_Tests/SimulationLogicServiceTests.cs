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
        var userInput = "forward";
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "left";
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "right";
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "reverse";
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "forward";
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "left";
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "right";
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "reverse";
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "forward";
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "left";
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "right";
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "reverse";
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "forward";
        var expectedDirection = CardinalDirection.West;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "left";
        var expectedDirection = CardinalDirection.South;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "right";
        var expectedDirection = CardinalDirection.North;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "reverse";
        var expectedDirection = CardinalDirection.East;

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.Equal(expectedDirection, result.CardinalDirection);
        Assert.NotNull(result);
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
        var userInput = "refuel";

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.GasValue == 20);
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("forward")]
    [InlineData("reverse")]
    public void Driving_ShouldReturn_LessFuel(string userInput)
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.North,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
        };

        //Act 
        var result = _sut.DecreaseStatusValues(userInput, status);

        //Assert
        Assert.True(result.GasValue < 20);
        Assert.NotNull(result);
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
        var userInput = "forward";
        var expectedGas = 0;

        //Act 
        var result = _sut.DecreaseStatusValues(userInput, status);

        //Assert
        Assert.True(result.GasValue == expectedGas);
        Assert.False(result.GasValue < expectedGas);
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData("left", CardinalDirection.North)]
    [InlineData("right", CardinalDirection.North)]
    [InlineData("forward", CardinalDirection.North)]
    [InlineData("reverse", CardinalDirection.North)]
    [InlineData("left", CardinalDirection.South)]
    [InlineData("right", CardinalDirection.South)]
    [InlineData("forward", CardinalDirection.South)]
    [InlineData("reverse", CardinalDirection.South)]
    [InlineData("left", CardinalDirection.East)]
    [InlineData("right", CardinalDirection.East)]
    [InlineData("forward", CardinalDirection.East)]
    [InlineData("reverse", CardinalDirection.East)]
    [InlineData("left", CardinalDirection.West)]
    [InlineData("right", CardinalDirection.West)]
    [InlineData("forward", CardinalDirection.West)]
    [InlineData("reverse", CardinalDirection.West)]
    public void EmptyFuel_ShouldReturn_SameDirection(string userInput, CardinalDirection startingDirection)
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
        Assert.NotNull(result);
    }

    #endregion

    #region ENERGY

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("forward")]
    [InlineData("reverse")]
    [InlineData("refuel")]
    public void DrivingAndFueling_ShouldReturn_LessEnergy(string userInput)
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            GasValue = 20
        };

        //Act 
        var result = _sut.DecreaseStatusValues(userInput, status);

        //Assert
        Assert.True(result.EnergyValue < 20);
        Assert.NotNull(result);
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
        var userInput = "rest";

        //Act 
        var result = _sut.PerformAction(userInput, status);

        //Assert
        Assert.True(result.EnergyValue == 20);
        Assert.NotNull(result);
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
        var userInput = "forward";
        var expectedEnergy = 0;

        //Act 
        var result = _sut.DecreaseStatusValues(userInput, status);

        //Assert
        Assert.True(result.EnergyValue == expectedEnergy);
        Assert.False(result.EnergyValue < expectedEnergy);
        Assert.NotNull(result);
    }

    #endregion


    #region INVALID

    [Fact]
    public void InvalidUserInput_ShouldReturn_NoChangeInDirection()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = "Koda";

        //Act and Assert
        Assert.Throws<InvalidOperationException>(() => _sut.PerformAction(userInput, status));
    }

    [Fact]
    public void NullUserInput_ShouldReturn_ThrownNullException()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };

        //Act and Assert
        Assert.Throws<InvalidOperationException>(() => _sut.PerformAction(null!, status));
    }

    [Fact]
    public void EmptyUserInput_ShouldReturn_ThrownNullException()
    {
        //Arrange 
        var status = new StatusDTO
        {
            CardinalDirection = CardinalDirection.West,
            MovementAction = MovementAction.Forward,
            EnergyValue = 20,
            GasValue = 20
        };
        var userInput = string.Empty;

        //Act and Assert
        Assert.Throws<InvalidOperationException>(() => _sut.PerformAction(userInput, status));
    }

    [Fact]
    public void NullStatusDTO_ShouldReturn_ThrownNullException()
    {
        //Arrange 
        var userInput = string.Empty;

        //Act and Assert
        Assert.Throws<InvalidOperationException>(() => _sut.PerformAction(userInput, null!));
    }

    #endregion
}

