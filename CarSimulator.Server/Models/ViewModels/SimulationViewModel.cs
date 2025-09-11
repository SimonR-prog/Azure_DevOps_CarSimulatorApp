using DataLogicLibrary.DTO;

namespace CarSimulator.Server.Models.ViewModels;

public class SimulationViewModel
{

    public bool IsRunning { get; set; } = false;

    public string SelectedAction { get; set; } = null!;

    public Car Car { get; set; } = null!;

    public Driver Driver { get; set; } = null!;

    public StatusDTO CurrentStatus { get; set; } = null!;

    public string CarStatusMessage { get; set; } = null!;

    public string DriverStatusMessage { get; set; } = null!;

    public string CurrentActionMessage { get; set; } = null!;
}
