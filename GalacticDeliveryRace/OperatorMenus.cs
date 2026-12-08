using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace
{
    public class OperatorMenus
    {
        private readonly IDriverRepo _drivers;
        private readonly IVehicleRepo _vehicles;
        private readonly IRouteRepo _routes;
        private readonly ITripEventsRepo _tripEvents;

        public OperatorMenus(IDriverRepo drivers, IVehicleRepo vehicles, IRouteRepo routes, ITripEventsRepo tripEvents)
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
        private static int MainMenuOptions()
        {
            while (true)
            {
                Console.WriteLine("Type an operation number from the menu below:");
                Console.WriteLine("(1) Manage drivers, vehicles and routes");
                Console.WriteLine("(2) Create and Track deliveries");
                Console.WriteLine("(3) Add an event to on-going delivery");
                Console.WriteLine("(4) Print trip summary");
                Console.WriteLine("(5) Quit");

                int num;
                var selectedOp = Console.ReadLine();
                while (!int.TryParse(selectedOp, out num))
                {
                    Console.WriteLine("Please select a number from the options above");
                    selectedOp = Console.ReadLine();
                }

                switch (num)
                {
                    case 1:
                        Console.WriteLine("Which operation?");
                        EntityManagementMenu();
                        break;
                    case 2:
                        // EntityManagementMenu();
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
                        Console.WriteLine($"{num} Is not a valid option");
                        break;
                }
            }
        }

        private static void EntityManagementMenu()
        {
            Console.WriteLine("(1) Add a driver");
            Console.WriteLine("(2) Update a Drive");
            Console.WriteLine("(3) Remove a Drive");
            Console.WriteLine("(4) Add a vehicle");
            Console.WriteLine("(5) Update a vehicle");
            Console.WriteLine("(6) Remove a vehicle");
            Console.WriteLine("(7) Add a route");
            Console.WriteLine("(8) Update a route");
            Console.WriteLine("(9) Remove a route");
            Console.WriteLine("(0) Return to previous menu");

            int num;
            var selectedOp = Console.ReadLine();
            while (!int.TryParse(selectedOp, out num))
            {
                Console.WriteLine("Please select a number from the options above");
                selectedOp = Console.ReadLine();
            }

            switch (num)
            {
                case 1:
                    Console.WriteLine("Which operation?");

                    break;
                case 2:

                    break;
                case 3:

                    break;
                case 4:

                    break;
                case 5:

                    break;
                case 6:

                    break;
                case 7:

                    break;
                case 8:

                    break;
                case 9:

                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine($"{num} Is not a valid option");
                    break;
            }
        }
    }
}
