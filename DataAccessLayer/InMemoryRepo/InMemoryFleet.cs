using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class InMemoryFleet
    {
        private int _routeId = 0;
        internal long GetNextRouteId()
        {
            return _routeId++;
        }
        public List<VehicleType> VehicleTypes { get; } = new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) };
        public  Dictionary<long, Driver> Drivers { get; } = new Dictionary<long, Driver>();
        public Dictionary<long, Vehicle> Vehicles { get; } = new Dictionary<long, Vehicle>();
        public Dictionary<long, Route> Routes { get; } = new Dictionary<long, Route>();
        public Dictionary<long, TripEvent> TripEvents { get; } = new Dictionary<long, TripEvent>();
    }
}
