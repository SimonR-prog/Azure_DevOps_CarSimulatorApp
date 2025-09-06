using APIServiceLibrary.Services;
using DataLogicLibrary.DirectionStrategies.Interfaces;
using DataLogicLibrary.DirectionStrategies;
using DataLogicLibrary.Factories;
using DataLogicLibrary.Services.Interfaces;
using DataLogicLibrary.Services;
using Moq;
using DataLogicLibrary.Infrastructure.Enums;
using CarSimulator.Server.Factories;

namespace CarSimulator.Server;

// ... (using-satser och namespace som tidigare)

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        builder.Services.AddScoped<ISimulationLogicService, SimulationLogicService>();
        builder.Services.AddScoped<IDirectionContext, DirectionContext>();
        builder.Services.AddScoped<IAPIService, APIService>();
        builder.Services.AddScoped<ICarFactory, CarFactory>();
        builder.Services.AddScoped<IDriverFactory, DriverFactory>();
        builder.Services.AddScoped<IStatusFactory, StatusFactory>();
        builder.Services.AddScoped<IStatusMessageService, StatusMessageService>();
        builder.Services.AddScoped<TurnLeftStrategy>();
        builder.Services.AddScoped<TurnRightStrategy>();
        builder.Services.AddScoped<DriveForwardStrategy>();
        builder.Services.AddScoped<ReverseStrategy>();

        builder.Services.AddScoped<SimulationLogicService.DirectionStrategyResolver>(serviceProvider => movementAction =>
        {
            return movementAction switch
            {
                MovementAction.Left => serviceProvider.GetRequiredService<TurnLeftStrategy>(),
                MovementAction.Right => serviceProvider.GetRequiredService<TurnRightStrategy>(),
                MovementAction.Forward => serviceProvider.GetRequiredService<DriveForwardStrategy>(),
                MovementAction.Backward => serviceProvider.GetRequiredService<ReverseStrategy>(),
                _ => throw new KeyNotFoundException(),
            };
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=CarSimulator}/{action=Index}/{id?}");

        app.Run();
    }
}
