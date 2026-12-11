using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface ITripRepo
    {
        bool AddTrip(Trip trip);
        bool Update(Trip trip);
        Trip? Remove(long id);
        IEnumerable<Trip> GetAllTrips();
        Trip? GetTripInfoById(long id);
        bool AddTripEvent(long tripId, TripEvent e);
        void MarkNotActive(long tripId);

    }
}
