using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class TripEventsRepo : ITripEventsRepo
    {
        private readonly InMemoryFleet _fleet;

        public TripEventsRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }
    }
}
