using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class RouteRepo : IRouteRepo
    {
        private readonly InMemoryFleet _fleet;
        public RouteRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }
    }
}
