namespace DataLogicLibrary.Services.Interfaces;

public interface IMessageDisplayService
{
    void DisplaySelectedAction(int userInput, int gasValue);
    void DisplayDriverStatusMessage(int value, string driverName);
    void DisplayCarStatusMessage(int value);
}
