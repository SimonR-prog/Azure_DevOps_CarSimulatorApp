using DataLogicLibrary.DTO;

namespace DataLogicLibrary.Services.Interfaces;

public interface ISimulationLogicService
{
    StatusDTO PerformAction(int userInput, StatusDTO currentStatus);

    StatusDTO DecreaseStatusValues(int userInput, StatusDTO currentStatus);

}
