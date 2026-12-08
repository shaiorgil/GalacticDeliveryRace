using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class DriverRepo : IDriverRepo
    {
        private readonly InMemoryFleet _fleet;
        public DriverRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }
    }
}
