using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class VehicleRepo : IVehicleRepo
    {
        private readonly InMemoryFleet _fleet;
        public VehicleRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }
    }
}
