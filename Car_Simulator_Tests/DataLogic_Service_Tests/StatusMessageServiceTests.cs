using DataLogicLibrary.Infrastructure.Enums;
using DataLogicLibrary.Services;

namespace Car_Simulator_Tests.DataLogic_Service_Tests;

public class StatusMessageServiceTests
{
    private StatusMessageService _sut;

    public StatusMessageServiceTests()
    {
        _sut = new StatusMessageService();
    }


    #region Current Action Message

    [Fact]
    public void NoFuel_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "left";
        var driverName = "Simon";
        var gasValue = 0;
        string expectedMessage = "Car has rolled to a stop! Refuel to drive the car!";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void LeftTurn_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "left";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Car turns and drives to the left";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void RightTurn_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "right";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Car turns and drives to the right";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void Forward_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "forward";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Car drives forward";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void Reverse_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "reverse";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Car reverses and drives backwards";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void Resting_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "rest";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Simon takes a rest";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void Refuel_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "refuel";
        var driverName = "Simon";
        var gasValue = 10;
        string expectedMessage = "Car refuels";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void Exit_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "exit";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Aborted simulation";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void BeforeStarting_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "";
        var driverName = "Simon";
        var gasValue = 20;
        string expectedMessage = "Car is stationary.";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    #endregion

    #region Driver Status Message

    [Fact]
    public void FullEnergy_AndStartedGame_ShouldReturn_Message()
    {
        //Arrange 
        var energyValue = 20;
        var userInput = "forward";
        var driverName = "Simon";
        string expectedMessage = "Simon is feeling rested.";

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void FullEnergy_AndNOTStartedGame_ShouldReturn_NoMessage()
    {
        //Arrange 
        var energyValue = 20;
        var userInput = "";
        var driverName = "Simon";
        string expectedMessage = null!;

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.Null(result);
    }

    [Fact]
    public void TenEnergy_ShouldReturn_Message()
    {
        //Arrange 
        var energyValue = 10;
        var userInput = "forward";
        var driverName = "Simon";
        string expectedMessage = "Simon is getting tired, consider taking a rest.";

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void FiveEnergy_ShouldReturn_Message()
    {
        //Arrange 
        var energyValue = 5;
        var userInput = "forward";
        var driverName = "Simon";
        string expectedMessage = "Simon is struggling to stay awake!";

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void ZeroEnergy_ShouldReturn_Message()
    {
        //Arrange 
        var energyValue = 0;
        var userInput = "forward";
        var driverName = "Simon";
        string expectedMessage = "Simon has fallen asleep!!!! WATCH OUT";

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }


    #endregion

    #region Car Status Message

    [Fact]
    public void FullFuel_AndStartedGame_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "forward";
        var gasValue = 20;
        string expectedMessage = "The car has plenty of gas.";

        //Act 
        var result = _sut.GetCarStatusMessage(gasValue, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void FullFuel_AndNOTStartedGame_ShouldReturn_NoMessage()
    {
        //Arrange 
        var userInput = "";
        var gasValue = 20;
        string expectedMessage = null!;

        //Act 
        var result = _sut.GetCarStatusMessage(gasValue, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.Null(result);
    }

    [Fact]
    public void TenFuel_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "forward";
        var gasValue = 10;
        string expectedMessage = "Car is running out of gas, consider refuelling the car.";

        //Act 
        var result = _sut.GetCarStatusMessage(gasValue, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void FiveFuel_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "forward";
        var gasValue = 5;
        string expectedMessage = "Car is almost out of gas!";

        //Act 
        var result = _sut.GetCarStatusMessage(gasValue, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void ZeroFuel_ShouldReturn_Message()
    {
        //Arrange 
        var userInput = "forward";
        var gasValue = 0;
        string expectedMessage = "Car is completely out of gas! You have to refuel to drive the car!";

        //Act 
        var result = _sut.GetCarStatusMessage(gasValue, userInput);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    #endregion

    #region INVALID

    [Fact]
    public void CurrentActionMessage_InvalidUserInput_ShouldReturn_Message()
    {
        //Arrange 
        var gasValue = 20;
        var userInput = "Koda";
        var driverName = "Simon";
        string expectedMessage = "Car is stationary.";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void CurrentActionMessage_EmptyUserInput_ShouldReturn_Message()
    {
        //Arrange 
        var gasValue = 20;
        var userInput = string.Empty;
        var driverName = "Simon";
        string expectedMessage = "Car is stationary.";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void CurrentActionMessage_NullUserInput_ShouldReturn_Message()
    {
        //Arrange 
        var gasValue = 20;
        string? userInput = null!;
        var driverName = "Simon";
        string expectedMessage = "Car is stationary.";

        //Act 
        var result = _sut.GetCurrentActionMessage(userInput, gasValue, driverName);

        //Assert
        Assert.Equal(expectedMessage, result);
        Assert.NotNull(result);
    }

    [Fact]
    public void DriverStatusMessage_NullUserInput_ShouldReturn_Null()
    {
        //Arrange 
        var energyValue = 20;
        string? userInput = null!;
        var driverName = "Simon";

        //Act 
        var result = _sut.GetDriverStatusMessage(energyValue, driverName, userInput);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public void CarStatusMessage_NullUserInput_ShouldReturn_Null()
    {
        //Arrange 
        var energyValue = 20;
        string? userInput = null!;

        //Act 
        var result = _sut.GetCarStatusMessage(energyValue, userInput);

        //Assert
        Assert.Null(result);
    }

    #endregion

}
