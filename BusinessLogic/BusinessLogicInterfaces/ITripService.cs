using BusinessLogic.Dtos;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripService
    {
        bool StartATrip(Trip trip);
        Trip? Remove(long id);
        bool CancelTrip(long id);
        IEnumerable<TripExpandedDetailsDto> GetAllTrips();
        bool AddTripEvent(long tripId, TripEvent e);
    }
}
