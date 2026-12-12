using Common.Entities;
using System.Collections.Concurrent;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{


    public class InMemoryFleet
    {
        private long _routeId = 0;
        private long  _tripId = 0;
        private long  _tripEvent = 0;

        internal long GetNextRouteId() => _routeId++;
        internal long GetNextTripId() => _tripId++;
        internal long GetNextTripEventId() => _tripEvent++;
        public List<VehicleType> VehicleTypes { get; } = new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) };
        public ConcurrentDictionary<long, Driver> Drivers { get; } = new ConcurrentDictionary<long, Driver>();
        public ConcurrentDictionary<long, Vehicle> Vehicles { get; } = new ConcurrentDictionary<long, Vehicle>();
        public ConcurrentDictionary<long, Route> Routes { get; } = new ConcurrentDictionary<long, Route>();
        public ConcurrentDictionary<long, Trip> Trips{ get; } = new ConcurrentDictionary<long, Trip>();
    }
}
