using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicServices
{
    public class TripService : ITripService
    {
        private readonly ITripRepo _tripRepo;
        public TripService(ITripRepo tripRepo)
        {
            _tripRepo = tripRepo;
        }

        public bool AddTrip(Trip trip)
        {
            return _tripRepo.AddTrip(trip);     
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
