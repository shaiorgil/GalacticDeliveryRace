using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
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
            int exitFlag = 0;
            while (exitFlag != -1)
            {
                exitFlag = MainMenuOptions();
            }
        }
        private int MainMenuOptions()
        {
            while (true)
            {
                Console.WriteLine("Type an operation number from the menu below:");
                Console.WriteLine("(1) Manage drivers");
                Console.WriteLine("(2) Manage vehicles");
                Console.WriteLine("(3) Manage routes");
                Console.WriteLine("(4) Create and Track deliveries");
                Console.WriteLine("(5) Add an event to on-going delivery");
                Console.WriteLine("(6) Print trip summary");
                Console.WriteLine("(7) Quit");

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
                        // EntityManagementMenu();
                        break;
                    case 4:
                        // EntityManagementMenu();
                        break;
                    case 5:
                        return -1;
                    default:
                        break;
                }
            }
        }

        private void VehicleManagementMenu()
        {

            Console.WriteLine("(1) Add a vehicle");
            Console.WriteLine("(2) Update a vehicle");
            Console.WriteLine("(3) Remove a vehicle");
            Console.WriteLine("(4) Add a route");
            Console.WriteLine("(0) Return to previous menu");

            Console.WriteLine("Please select a number from the options above");
            int num = GetIntFromUser();

            try
            {
                switch (num)
                {
                    case 1:
                        Console.WriteLine("Vehicle type to add?");
                        List<VehicleType> types;
                        var type = SelectFromVehicleTypes();
                        Console.WriteLine("Vehicle id to add?");
                        long id = GetLongFromUser();

                        if (_vehicles.AddVehicle(new Vehicle(id, type)))
                            PrintResult($"Vehicle type {type.TypeName}, id {id} added sucessfully", ConsoleColor.Green);
                        else
                            PrintResult("Failed to add Vehicle, this id already exists", ConsoleColor.Red);
                        break;
                    case 2:
                        Console.WriteLine("Vehicle Id to update?");
                        id = GetLongFromUser();
                        Console.WriteLine("Vehicle type to chnage to?");
                        type = SelectFromVehicleTypes();
                        if (_vehicles.UpdateVehicle(new Vehicle(id, type)))
                            PrintResult($"Vehicle {id}, updated sucessfully", ConsoleColor.Green);
                        else
                            PrintResult($"Failed to update vehicle with id {id}. Make sure the vehicle had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 3:
                        //Console.WriteLine("Driver Id to delete?");
                        //id = GetLongFromUser();
                        //var driver = _drivers.Remove(id);
                        //if (driver != null)
                        //    PrintResult($"Driver name {driver.Name}, id {driver.DriverId} sucessfully removed", ConsoleColor.Green);
                        //else
                        //    PrintResult($"Failed to remove driver with id {id}, id doesn't exist. Make sure the driver had already been added, and validate id details", ConsoleColor.Red);
                        break;
                    case 4:
                        //var drivers = _drivers.GetAllDrivers();
                        //foreach (var d in drivers)
                        //    Console.WriteLine($"Id: {d.Key}, Driver Name: {d.Value.Name} ");
                        break;
                    case 0:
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
                        Console.WriteLine("Driver Name to add?");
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
                            Console.WriteLine($"Id: {d.Key}, Driver Name: {d.Value.Name} ");
                        break;
                    case 0:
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
