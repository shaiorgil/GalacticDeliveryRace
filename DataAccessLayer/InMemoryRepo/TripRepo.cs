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

        public IEnumerable<Trip> GetAllTrips()
        {
            throw new NotImplementedException();
        }

        public Trip? Remove(long id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Trip trip)
        {
            throw new NotImplementedException();
        }
    }
}
