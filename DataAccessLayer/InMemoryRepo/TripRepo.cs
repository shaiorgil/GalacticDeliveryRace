using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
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

        public bool AddTripEvent(long tripId, TripEvent e)
        {
            if (!_fleet.Trips.TryGetValue(tripId, out var trip))
                return false;

            e.Id = _fleet.GetNextTripEventId();
            trip.TripEvents.Enqueue(e);
            return true;
        }

        public void MarkNotActive(long tripId)
        {
            _fleet.Trips[tripId].IsActive = false;
        }

        public IEnumerable<Trip> GetAllTrips()
        {
            return _fleet.Trips.Values;
        }

        public Trip? GetTripInfoById(long id)
        {
            _fleet.Trips.TryGetValue(id, out var trip);
            return trip;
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
