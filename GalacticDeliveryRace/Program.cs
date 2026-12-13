using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.BusinessLogicServices;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GalacticDeliveryRace
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, dear operator!");

            try
            {
                var services = new ServiceCollection();

                services.AddSingleton<InMemoryFleet>();
                services.AddSingleton<IDriverRepo, DriverRepo>();
                services.AddSingleton<IVehicleRepo, VehicleRepo>();
                services.AddSingleton<IRouteRepo, RouteRepo>();
                services.AddSingleton<ITripRepo, TripRepo>();
                services.AddSingleton<ITripService, TripService>();
                services.AddSingleton<IRouteService, RouteService>();
                services.AddSingleton<IVehicleService, VehicleService>();
                services.AddSingleton<IDriverService, DriverService>();
                services.AddSingleton<ITripManager>(sp => new TripManager(sp.GetRequiredService<ITripRepo>(), TimeProvider.System, TimeSpan.FromSeconds(7)));
                services.AddSingleton<OperatorMenus>();

                using var provider = services.BuildServiceProvider();
                provider.GetRequiredService<OperatorMenus>().ExecuteMenu();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Caught exception and exiting. Details: {ex.Message}");
            }
        }
    }
}
