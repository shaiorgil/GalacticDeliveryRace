using GalacticDeliveryRace.DataAccessLayer.Entities;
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

        public bool AddRoute(Route route)
        {
            return _fleet.Routes.TryAdd(_fleet.GetNextRouteId(), route);
        }      

        public IEnumerable<Route> GetAllRoutes()
        {
            throw new NotImplementedException();
        }

        public bool RemoveRoute(long id)
        {
            throw new NotImplementedException();
        }

        public bool UpdateRoute(Route route)
        {
            throw new NotImplementedException();
        }
    }
}
