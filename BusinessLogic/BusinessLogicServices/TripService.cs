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
        private readonly TripManager _tripManager;
        public TripService(ITripRepo tripRepo, TripManager tripManager)
        {
            _tripRepo = tripRepo;
            _tripManager = tripManager;
        }

        public bool StartATrip(Trip trip)
        {
            if (_tripRepo.AddTrip(trip))
            {
                _tripManager.StartTrip(trip);
                return true;
            }

            return false;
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
