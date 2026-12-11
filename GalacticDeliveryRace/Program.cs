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
                //    services.AddSingleton<ITripEventRepo, TripEventRepo>();
                //    services.AddSingleton<ITripEventService, TripEventService>();
                services.AddSingleton<IRouteService, RouteService>();
                services.AddSingleton<IVehicleService, VehicleService>();
                services.AddSingleton<IDriverService, DriverService>();
                services.AddSingleton<TripManager>();
                services.AddSingleton<OperatorMenus>();

                using var provider = services.BuildServiceProvider();
                provider.GetRequiredService<OperatorMenus>().ExecuteMenu();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Caught excption and exiting. Details: {ex.Message}");
            }
        }
    }
}
