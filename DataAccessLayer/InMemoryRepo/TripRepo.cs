using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class TripRepo : ITripRepo
    {
        private readonly InMemoryFleet _fleet;

        public TripRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }

        public bool AddTrip(Trip trip)
        {
            trip.TripId = _fleet.GetNextTripId();
            return _fleet.Trips.TryAdd(trip.TripId, trip);
        }

        public void AddTripEvent(long tripId, TripEvent e)
        {
            if (!_fleet.Trips.TryGetValue(tripId, out var trip))
            {
                Console.WriteLine($"\t\t\t\t\t internal.... skipped event, tripid: {tripId}, event: {e.Details}, {e.TripEventType}");
                return;
            }

            e.Id = _fleet.GetNextTripEventId();
            trip.TripEvents.Enqueue(e);
            Console.WriteLine($"\t\t\t\t\t internal.... Added event, tripid: {trip.TripId}, event: {e.Details}, {e.TripEventType}");
        }

        public IEnumerable<Trip> GetAllTrips()
        {
            throw new NotImplementedException();
        }

        public Trip? Remove(long id)
        {
            throw new NotImplementedException(); //tryremove
        }

        public bool Update(Trip trip)
        {
            throw new NotImplementedException();
        }
    }
}
