using Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripManager
    {
        void StartTrip(Trip trip);
        bool CancelTrip(long tripId);
        bool IsActive(long tripId);
    }
}
