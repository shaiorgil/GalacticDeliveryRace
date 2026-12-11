using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Dtos
{
    public record TripExpandedDetailsDto(long TripId, bool IsActive, string Origin, string Destination, int checkpointsAmount, string DriverName, long VehicleId, string VehicleType);
}
