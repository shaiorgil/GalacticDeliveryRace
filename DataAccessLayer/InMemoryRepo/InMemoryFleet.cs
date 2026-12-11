using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public enum GalacticEvents
    {
        AsteroidField,
        CosmicStorm,
        EmergencyManintenance,
        NewZealandCrewBreak,
        Unexpected,
        ErrorOccured,
        RouteStarted,
        RouteCompleted,
        CheckpointReached,
        TripCanceled
    }


    public class InMemoryFleet
    {
        private long _routeId = 0;
        private long  _tripId = 0;
        private long  _tripEvent = 0;

        internal long GetNextRouteId() => _routeId++;
        internal long GetNextTripId() => _tripId++;
        internal long GetNextTripEventId() => _tripEvent++;
        public List<VehicleType> VehicleTypes { get; } = new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) };
        public  Dictionary<long, Driver> Drivers { get; } = new Dictionary<long, Driver>();
        public Dictionary<long, Vehicle> Vehicles { get; } = new Dictionary<long, Vehicle>();
        public Dictionary<long, Route> Routes { get; } = new Dictionary<long, Route>();
        public ConcurrentDictionary<long, Trip> Trips{ get; } = new ConcurrentDictionary<long, Trip>();
        //public Dictionary<long, TripEvent> TripEvents { get; } = new Dictionary<long, TripEvent>();
    }
}
