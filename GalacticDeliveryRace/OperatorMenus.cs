using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.Dtos;
using Common.Entities;
using System.Text;

namespace GalacticDeliveryRace
{
    public class OperatorMenus
    {
        private readonly IDriverService _drivers;
        private readonly IVehicleService _vehicles;
        private readonly IRouteService _routes;
        private readonly ITripService _trips;

        public OperatorMenus(IDriverService drivers, IVehicleService vehicles, IRouteService routes, ITripService trips)
        {
            _drivers = drivers;
            _vehicles = vehicles;
            _routes = routes;
            _trips = trips;
        }

        public void ExecuteMenu()
        {
            MainMenuOptions();
        }
        private void MainMenuOptions()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Type an operation number from the menu below:");
                Console.WriteLine("(1) Manage drivers");
                Console.WriteLine("(2) Manage vehicles");
                Console.WriteLine("(3) Manage routes");
                Console.WriteLine("(4) Manage trips and trip-events");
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
                        TripManagementMenu();
                        break;
                    case 0:
                        Console.WriteLine("Thank you for using Galactic Delivery Race software, come again!");
                        return;
                    default:
                        Console.WriteLine("Option not in menu\n");
                        Console.WriteLine("\nHit Enter to proceed");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void TripManagementMenu()
        {

            Console.WriteLine("(1) Start a trip");
            Console.WriteLine("(2) Add an event to an ongoing trip");
            Console.WriteLine("(3) Stop (cancel) a trip");
            Console.WriteLine("(4) Show all (active and non-active) trips");
            Console.WriteLine("(5) Show a single trip summary");
            Console.WriteLine("(6) Remove (delete) a trip");
            Console.WriteLine("(0) Return to previous menu");

            Console.WriteLine("Please select a number from the options above");
            int num = GetIntFromUser();

            try
            {
                switch (num)
                {
                    case 1:
                        Console.WriteLine("Select route id for the trip");
                        var route = GetRouteFromUser();
                        if (route == null)
                        {
                            Console.WriteLine("Error: bad route id selected. Try again.");
                            return;
                        }
                        Console.WriteLine("Select vehicle id for the trip");
                        var vehicle = GetVehicleFromUser();
                        if (vehicle == null)
                        {
                            Console.WriteLine("Error: bad vehicle id selected. Try again.");
                            return;
                        }

                        Console.WriteLine("Select driver id for the trip");
                        var driver = GetDriverFromUser();
                        if (driver == null)
                        {
                            Console.WriteLine("Error: bad driver id selected. Try again.");
                            return;
                        }

                        if (_trips.StartATrip(route, driver, vehicle))
                            PrintResult($"Trip created: \nRoute: {route.Id}\nDriver: {driver.DriverId}\nVehicle: {vehicle.VehicleId}", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to add Trip", ConsoleColor.Red);
                        break;

                    case 2:
                        Console.WriteLine("Select trip id");
                        var tripId = SelectTripForUser(true);
                        if (tripId == -1)
                        {
                            Console.WriteLine("Error: bad trip id selected. Try again.");
                            return;
                        }

                        Console.WriteLine("Choose an event type to add: ");
                        for (var i = 0; i < 6; i++)
                            Console.WriteLine($"({i}) {(GalacticEventsEnum)i} ");

                        var userSelection = GetIntFromUser();
                        if (userSelection < 0 || userSelection > 5)
                        {
                            Console.WriteLine("Error: select from available options only. Please start over");
                            return;
                        }
                        string description = string.Empty;
                        if (userSelection == (int)GalacticEventsEnum.Unexpected || userSelection == (int)GalacticEventsEnum.ErrorOccured)
                        {
                            Console.WriteLine("Provide additional details (free text)");
                            description = GetStringFromUser();
                        }

                        if (_trips.AddTripEvent(tripId, description, DateTime.UtcNow, (GalacticEventsEnum)userSelection))
                            PrintResult($"Event sucessfully added", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to add event", ConsoleColor.Red);
                        break;
                    case 3:

                        Console.WriteLine("Select trip id");
                        tripId = SelectTripForUser(true);
                        if (tripId == -1)
                        {
                            Console.WriteLine("Error: bad trip id selected. Try again.");
                            return;
                        }
                        if (_trips.CancelTrip(tripId))
                            PrintResult($"Trip sucessfully canceled", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to cancel trip", ConsoleColor.Red);
                        break;

                    case 4:
                        SelectTripForUser(false);
                        break;

                    case 5:
                        Console.WriteLine("Select trip id");
                        tripId = SelectTripForUser(true);
                        if (tripId == -1)
                        {
                            Console.WriteLine("Error: bad trip id selected. Try again.");
                            return;
                        }

                        var tripSummary = _trips.GetTripSummary(tripId);
                        if (tripSummary == null)
                        {
                            Console.WriteLine("Error: trip id not found. Try again.");
                            return;
                        }

                        Console.WriteLine($"\tTrip summary:\nId: {tripSummary.TripId}, Origin: {tripSummary.Origin}, Destination: {tripSummary.Destination}\n" +
                            $"Checkpoints: {string.Join(", ", tripSummary.CheckpointsVisited.Select(x => x.Name))}\n" +
                            $"Driver id: {tripSummary.DriverId}, Driver name: {tripSummary.DriverName}\n " +
                            $"Vehicle id: {tripSummary.VehicleId}, VehicleType: {tripSummary.VehicleType}, Vehicle capacity: {tripSummary.VehicleCapacity}\n" +
                            $"Trip events: \n\t{string.Join("\n\t", tripSummary.Events.Select(x => PrintEventSum(x)))}\n");

                        break;

                    case 6:
                        Console.WriteLine("Select trip id");
                        tripId = SelectTripForUser(true);
                        if (tripId == -1)
                        {
                            Console.WriteLine("Error: bad trip id selected. Try again.");
                            return;
                        }
                        var trip = _trips.RemoveTrip(tripId);
                        if (trip != null)
                            PrintResult($"Trip id {tripId} sucessfully removed", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to remove trip, id doesn't exist. Make sure the trip had already been added, and validate id details", ConsoleColor.Red);
                        break;

                    case 0:
                        return;
                    default:
                        Console.WriteLine("Option not in menu");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
            finally
            {
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
            }
        }

        private string PrintEventSum(TripEvent te)
        {
            var sb = new StringBuilder();
            sb.Append($"Event Type: {te.TripEventType} |");
            sb.Append($"\tTime (UTC): {te.UTCTime} |");
            sb.Append($"\tDetails   : {te.Details}");
            return sb.ToString();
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
                        if (_routes.AddRoute(route))
                            PrintResult($"Route {route.Name} created: \nOrigin: {route.Origin}\nDestination: {route.Destination}\nCheckpoints: {string.Join(", ", route.Checkpoints.Select(x => x.Name))}", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to add route {route!.Name}", ConsoleColor.Red);
                        break;

                    case 2:
                        Console.WriteLine("Which route Id to update?");

                        route = GetRouteFromUser();
                        if (route == null)
                            return;

                        route = FillRouteDataFromUser(route);

                        if (_routes.UpdateRoute(route))
                            PrintResult($"Route {route.Id}, updated sucessfully", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to update route with id {route.Id}. Make sure the route had already been added, and validate id details", ConsoleColor.Red);
                        break;

                    case 3:
                        Console.WriteLine("Route Id to remove?");
                        route = GetRouteFromUser();
                        if (route == null)
                            return;
                        route = _routes.RemoveRoute(route.Id);
                        if (route != null)
                            PrintResult($"Route {route.Name} id {route.Id} sucessfully removed", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to remove route, id doesn't exist. Make sure the route had already been added, and validate id details", ConsoleColor.Red);
                        break;

                    case 4:
                        var routes = _routes.GetAllRoutes().ToList();
                        foreach (var r in routes)
                            Console.WriteLine($"\tRoute: {r.Name}\n\tRouteId: {r.Id} \n\tOrigin: {r.Origin}\n\tDestination: {r.Destination}\n\tCheckpoints: {string.Join(", ", r.Checkpoints.Select(x => x.Name))}\n");
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Option not in menu");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
            finally
            {
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
            }
        }

        private Driver? GetDriverFromUser()
        {
            var drivers = _drivers.GetAllDrivers();
            foreach (var d in drivers)
                Console.WriteLine($"\tDriver id: {d.DriverId}, Driver name: {d.Name}");

            var id = GetLongFromUser();
            var driver = drivers.FirstOrDefault(x => x.DriverId == id);

            return driver;
        }

        private Vehicle? GetVehicleFromUser()
        {
            var vehicles = _vehicles.GetAllVehicles();
            foreach (var v in vehicles)
                Console.WriteLine($"\tVehicle id: {v.VehicleId}, Vehicle type: {v.Type.TypeName}");

            var id = GetLongFromUser();
            var vehicle = vehicles.FirstOrDefault(x => x.VehicleId == id);

            return vehicle;
        }

        private long SelectTripForUser(bool waitForInput)
        {
            var trips = _trips.GetAllTrips().ToList();

            Console.WriteLine("\tTrips:");
            foreach (var t in trips)
                Console.WriteLine($"\tTrip Id: {t.TripId}, {(t.IsActive ? "Active" : "Not-Active")}, Origin: {t.Origin}, " +
                    $"Destination: {t.Destination}, Progress: {t.CurrentProgress}/{t.CheckpointsAmount + 2}, Driver: {t.DriverName}, Vehicle id: {t.VehicleId}, VehicleType: {t.VehicleType}");

            if (trips.Count() == 0 || !waitForInput)
                return -1;

            return GetLongFromUser();

        }

        private Route? GetRouteFromUser()
        {
            var routes = _routes.GetAllRoutes();
            foreach (var r in routes)
                Console.WriteLine($"\tRoute Id: {r.Id}, Route name: {r.Name}");

            var id = GetLongFromUser();
            var route = routes.FirstOrDefault(x => x.Id == id);

            return route;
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
                        if (type == null)
                        {
                            Console.WriteLine("Error: bad type selected. Try again.");
                            return;
                        }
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
                        if (type == null)
                        {
                            Console.WriteLine("Error: bad type id selected. Try again.");
                            return;
                        }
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
                        return;
                    default:
                        Console.WriteLine("Option not in menu");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
            finally
            {
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
            }
        }

        private VehicleType? SelectFromVehicleTypes()
        {
            var types = _vehicles.GetAllVehicleTypes().ToList();
            for (var i = 0; i < types.Count(); i++)
                Console.WriteLine($"\t({i}) {types[i].TypeName}");
            int typeSelection = GetIntFromUser();
            if (typeSelection < 0 || typeSelection > types.Count())
                return null;
            return types[typeSelection];
        }

        private void DriverManagementMenu()
        {
            Console.WriteLine("(1) Add a driver");
            Console.WriteLine("(2) Update a driver");
            Console.WriteLine("(3) Remove a driver");
            Console.WriteLine("(4) Show all drivers");
            Console.WriteLine("(0) Return to previous menu");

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
                        return;
                    default:
                        Console.WriteLine("Option not in menu");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurd {ex.Message}\nReturning to Main Menu");
            }
            finally
            {
                Console.WriteLine("\n\nHit Enter to proceed to main menu");
                Console.ReadLine();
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
