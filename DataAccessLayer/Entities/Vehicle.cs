using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Vehicle
    {

        private readonly int _capacityTons;

        public int CapacityTons { get; private set; }

        // VehicleId shouldn't change
        public long VehicleId { get; }

        public Vehicle(long vehicleId, int capacityTons)
        {
            VehicleId = vehicleId;
            _capacityTons = capacityTons;
        }

    }
}
