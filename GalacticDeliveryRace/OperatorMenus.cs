using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Net.NetworkInformation;
using System.Text;
using System.Xml.Linq;

namespace GalacticDeliveryRace
{
    public class OperatorMenus
    {
        private readonly IDriverService _drivers;
        private readonly IVehicleService _vehicles;
        private readonly IRouteService _routes;
        private readonly ITripEventService _tripEvents;

        public OperatorMenus(IDriverService drivers, IVehicleService vehicles, IRouteService routes, ITripEventService tripEvents)
        {
            _drivers = drivers;
            _vehicles = vehicles;
            _routes = routes;
            _tripEvents = tripEvents;
        }

        public void ExecuteMenu()
        {
            MainMenuOptions();
        }
        private void MainMenuOptions()
        {
            while (true)
            {
                Console.WriteLine("Type an operation number from the menu below:");
                Console.WriteLine("(1) Manage drivers");
                Console.WriteLine("(2) Manage vehicles");
                Console.WriteLine("(3) Manage routes");
                Console.WriteLine("(4) Manage trips and trip-events"); // "(7) Print trip summary" // Add an event to on-going delivery // Create and Track deliveries"
                Console.WriteLine("(0) Quit");

                Console.WriteLine("Please select a number from the options above");
                int num = GetIntFromUser();

                switch (num)
                {
                    case 1:
                        Console.WriteLine("Which operation?");
                        DriverManagementMenu();
                        break;
                    case 2:
                        VehicleManagementMenu();
                        break;
                    case 3:
                        RouteManagementMenu();
                        break;
                    case 4:
                        // EntityManagementMenu();
                        break;
                    case 5:
                        break;
                    case 0:
                        Console.WriteLine("Thank you for using Galactic Delivery Race software, come again!");
                        return;
                    default:
                        break;
                }
            }
        }

        private void RouteManagementMenu()
        {

            Console.WriteLine("(1) Add a route");
            Console.WriteLine("(2) Update a route");
            Console.WriteLine("(3) Remove a route");
            Console.WriteLine("(4) Show all routes");
            Console.WriteLine("(0) Return to previous menu");

            Console.WriteLine("Please select a number from the options above");
            int num = GetIntFromUser();

            try
            {
                switch (num)
                {
                    case 1:
                        var route = FillRouteDataFromUser(null);
                        if (_routes.AddRoute(route!))
                            PrintResult($"Route {route!.Name} created: \nOrigin: {route.Origin}\nDestination: {route.Destination}\nCheckpoints: {string.Join(", ", route.Checkpoints.Select(x => x.Name))}", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to add route {route!.Name}", ConsoleColor.Red);
                        break;
                    case 2:
                        Console.WriteLine("Which route Id to update?");

                        var routes = _routes.GetAllRoutes().ToList();
                        foreach (var r in routes)
                            Console.WriteLine($"\tRoute Id: {r.Id}, Route name: {r.Name}");

                        var id = GetLongFromUser();
                        route = routes.First(x => x.Id == id);
                        if (route == null)
                        {
                            Console.WriteLine($"Error: Route {id} not found");
                            return;
                        }

                        route = FillRouteDataFromUser(route);

                        if (_routes.UpdateRoute(route))
                            PrintResult($"Route {id}, updated sucessfully", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to update route with id {id}. Make sure the route had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 3:
                        Console.WriteLine("Route Id to remove?");
                        foreach (var r in _routes.GetAllRoutes().ToList())
                            Console.WriteLine($"\tRoute Id: {r.Id}, Route name: {r.Name}");

                        id = GetLongFromUser();
                        route = _routes.RemoveRoute(id);
                        if (route != null)
                            PrintResult($"Route {route.Name} id {id} sucessfully removed", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to remove route with id {id}, id doesn't exist. Make sure the route had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 4:
                        routes = _routes.GetAllRoutes().ToList();
                        foreach (var r in routes)
                            Console.WriteLine($"\tRoute: {r.Name}\n\tRouteId: {r.Id} \n\tOrigin: {r.Origin}\n\tDestination: {r.Destination}\n\tCheckpoints: {string.Join(", ", r.Checkpoints.Select(x => x.Name))}\n");
                        break;
                    case 0:
                        Console.Clear();
                        return;
                    default:
                        break;
                }
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
        }

        private static Route FillRouteDataFromUser(Route? route)
        {
            Console.WriteLine("Route name?");
            var name = GetStringFromUser();
            Console.WriteLine("Route origin? (free text)");
            var origin = GetStringFromUser();
            Console.WriteLine("Route destination? (free text)");
            var destination = GetStringFromUser();
            var checkpoints = GetCheckpointsFromUser();
            if (route == null)
                return new Route(name, origin, destination, checkpoints);

            route.Name = name;
            route.Origin = origin;
            route.Destination = destination;
            route.Checkpoints = checkpoints;
            return route;
        }

        private static IEnumerable<Checkpoint> GetCheckpointsFromUser()
        {
            Console.WriteLine("How many checkpoints?");
            var numOfCheckpoints = GetIntFromUser();
            var checkpoints = new List<Checkpoint>();
            for (var i = 0; i < numOfCheckpoints; i++)
            {
                Console.WriteLine($"Checkpoint ({i + 1})'s name:");
                checkpoints.Add(new Checkpoint(GetStringFromUser()));
            }

            return checkpoints;
        }

        private void VehicleManagementMenu()
        {

            Console.WriteLine("(1) Add a vehicle");
            Console.WriteLine("(2) Update a vehicle");
            Console.WriteLine("(3) Remove a vehicle");
            Console.WriteLine("(4) Show all vehicles");
            Console.WriteLine("(0) Return to previous menu");

            Console.WriteLine("Please select a number from the options above");
            int num = GetIntFromUser();

            try
            {
                switch (num)
                {
                    case 1:
                        Console.WriteLine("Vehicle type?");
                        var type = SelectFromVehicleTypes();
                        Console.WriteLine("Vehicle id to add?");
                        long id = GetLongFromUser();

                        if (_vehicles.AddVehicle(new Vehicle(id, type)))
                            PrintResult($"Vehicle type {type.TypeName}, id {id} added sucessfully", ConsoleColor.Green);
                        else
                            PrintResult("Failed to add vehicle, this id already exists", ConsoleColor.Red);
                        break;
                    case 2:
                        Console.WriteLine("Vehicle Id to update?");
                        id = GetLongFromUser();
                        Console.WriteLine("Vehicle type to set?");
                        type = SelectFromVehicleTypes();
                        if (_vehicles.UpdateVehicle(new Vehicle(id, type)))
                            PrintResult($"Vehicle {id}, updated sucessfully", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to update vehicle with id {id}. Make sure the vehicle had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 3:
                        Console.WriteLine("Vehicle Id to remove?");
                        id = GetLongFromUser();
                        if (_vehicles.RemoveVehicle(id))
                            PrintResult($"Vehicle id {id} sucessfully removed", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to remove vehicle with id {id}, id doesn't exist. Make sure the vehicle had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 4:
                        var vehicles = _vehicles.GetAllVehicles();
                        foreach (var v in vehicles)
                            Console.WriteLine($"\tId: {v.VehicleId}, Vehicle Type: {v.Type.TypeName} ");
                        break;
                    case 0:
                        Console.Clear();
                        return;
                    default:
                        break;
                }
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
        }

        private VehicleType SelectFromVehicleTypes()
        {
            var types = _vehicles.GetAllVehicleTypes().ToList();
            for (var i = 0; i < types.Count(); i++)
                Console.WriteLine($"\t({i}) {types[i].TypeName}");
            int typeSelection = GetIntFromUser();
            return types[typeSelection];
        }

        private void DriverManagementMenu()
        {
            Console.WriteLine("(1) Add a driver");
            Console.WriteLine("(2) Update a driver");
            Console.WriteLine("(3) Remove a driver");
            Console.WriteLine("(4) Show all drivers");
            Console.WriteLine("(0) Return to previous menu");
            //Console.WriteLine("(7) Add a route");
            //Console.WriteLine("(8) Update a route");
            //Console.WriteLine("(9) Remove a route");

            Console.WriteLine("Please select a number from the options above");
            int num = GetIntFromUser();

            try
            {
                switch (num)
                {
                    case 1:
                        Console.WriteLine("Driver Name?");
                        string name = GetStringFromUser();
                        Console.WriteLine("Driver Id?");
                        long id = GetLongFromUser();
                        if (_drivers.Add(new Driver(id, name)))
                            PrintResult($"Driver name {name}, id {id} added sucessfully", ConsoleColor.Green);
                        else
                            PrintResult("Failed to add driver, this id already exists", ConsoleColor.Red);
                        break;
                    case 2:
                        Console.WriteLine("Driver Id to update?");
                        id = GetLongFromUser();
                        Console.WriteLine("New driver Name?");
                        name = GetStringFromUser();
                        if (_drivers.Update(new Driver(id, name)))
                            PrintResult($"Driver name {name}, id {id} updated sucessfully", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to update driver with id {id}. Make sure the driver had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 3:
                        Console.WriteLine("Driver Id to remove?");
                        id = GetLongFromUser();
                        var driver = _drivers.Remove(id);
                        if (driver != null)
                            PrintResult($"Driver name {driver.Name}, id {driver.DriverId} sucessfully removed", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to remove driver with id {id}, id doesn't exist. Make sure the driver had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 4:
                        var drivers = _drivers.GetAllDrivers();
                        foreach (var d in drivers)
                            Console.WriteLine($"\tId: {d.DriverId}, Driver Name: {d.Name} ");
                        break;
                    case 0:
                        Console.Clear();
                        return;
                    default:
                        break;
                }
                Console.WriteLine("\n\nHit Enter for main menu");
                Console.ReadLine();
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
        }

        private static void PrintResult(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        private static string GetStringFromUser()
        {
            string name = Console.ReadLine()!;
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid input, try again");
                name = Console.ReadLine()!;
            }

            return name.Trim();
        }

        private static int GetIntFromUser()
        {
            int num;
            var selectedOp = Console.ReadLine();
            while (!int.TryParse(selectedOp, out num))
            {
                Console.WriteLine("Invalid input, try again");
                selectedOp = Console.ReadLine();
            }

            return num;
        }

        private static long GetLongFromUser()
        {
            long num;
            var selectedOp = Console.ReadLine();
            while (!long.TryParse(selectedOp, out num))
            {
                Console.WriteLine("Invalid input, try again");
                selectedOp = Console.ReadLine();
            }

            return num;
        }
    }
}
