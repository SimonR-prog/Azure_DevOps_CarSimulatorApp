using DataLogicLibrary.Services.Interfaces;

namespace DataLogicLibrary.Services;

public class StatusMessageService : IStatusMessageService
{
    public string GetCurrentActionMessage(string userInput, int gasValue, string driverName)
    {
        if (userInput != "refuel" && gasValue == 0)
            return "Car has rolled to a stop! Refuel to drive the car!";

        return userInput switch
        {
            "left" => "Car turns and drives to the left",
            "right" => "Car turns and drives to the right",
            "forward" => "Car drives forward",
            "reverse" => "Car reverses and drives backwards",
            "rest" => $"{driverName} takes a rest",
            "refuel" => "Car refuels",
            "exit" => "Aborted simulation",
            _ => "Car is stationary."
        };
    }

    public string? GetDriverStatusMessage(int energyValue, string driverName)
    {
        if (energyValue <= 10 && energyValue > 5)
            return $"{driverName} is getting tired, consider taking a rest.";

        if (energyValue <= 5 && energyValue >= 1)
            return $"{driverName} is struggling to stay awake!";

        if (energyValue == 0)
            return $"{driverName} has fallen asleep!!!! WATCH OUT";

        return null;
    }

    public string? GetCarStatusMessage(int gasValue)
    {
        if (gasValue <= 10 && gasValue > 5)
            return "Car is running out of gas, consider refuelling the car.";

        if (gasValue <= 5 && gasValue >= 1)
            return "Car is almost out of gas!";

        if (gasValue == 0)
            return "Car is completely out of gas! You have to refuel to drive the car!";

        return null;
    }
}
