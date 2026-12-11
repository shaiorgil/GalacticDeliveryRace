using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripService
    {
        bool StartATrip(Trip trip);
        bool Update(Trip trip);
        Trip? Remove(long id);
        IEnumerable<Trip> GetAllTrips();
    }
}
