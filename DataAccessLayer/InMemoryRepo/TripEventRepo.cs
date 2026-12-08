using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class TripEventRepo : ITripEventRepo
    {
        private readonly InMemoryFleet _fleet;

        public TripEventRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }
    }
}
