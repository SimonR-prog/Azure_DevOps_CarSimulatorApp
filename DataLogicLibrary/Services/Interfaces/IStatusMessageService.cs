namespace DataLogicLibrary.Services.Interfaces;

public interface IStatusMessageService
{
    string? GetCurrentActionMessage(string userInput, int gasValue, string driverName);
    string? GetDriverStatusMessage(int value, string driverName, string userInput);
    string? GetCarStatusMessage(int value, string userInput);
}
