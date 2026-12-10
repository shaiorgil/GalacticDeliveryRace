using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Vehicle
    {
        public VehicleType Type{ get; set; }

        // Vehicle Id shouldn't change
        public long VehicleId { get; }

        public Vehicle(long vehicleId, VehicleType type)
        {
            VehicleId = vehicleId;
            Type = type;
        }
    }
}
