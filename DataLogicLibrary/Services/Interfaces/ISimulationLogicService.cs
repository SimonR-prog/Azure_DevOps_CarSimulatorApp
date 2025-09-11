using DataLogicLibrary.DTO;

namespace DataLogicLibrary.Services.Interfaces;

public interface ISimulationLogicService
{
    StatusDTO PerformAction(string userInput, StatusDTO currentStatus);

    StatusDTO DecreaseStatusValues(string userInput, StatusDTO currentStatus);

}
