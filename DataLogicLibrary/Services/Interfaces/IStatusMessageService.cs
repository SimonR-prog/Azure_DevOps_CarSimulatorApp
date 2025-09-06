namespace DataLogicLibrary.Services.Interfaces;

public interface IStatusMessageService
{
    string? GetCurrentActionMessage(int userInput, int gasValue, string driverName);
    string? GetDriverStatusMessage(int value, string driverName);
    string? GetCarStatusMessage(int value);


}
