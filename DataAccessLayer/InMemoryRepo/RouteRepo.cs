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
            route.Id = _fleet.GetNextRouteId();
            return _fleet.Routes.TryAdd(route.Id, route);
        }

        public IEnumerable<Route> GetAllRoutes()
        {
            return _fleet.Routes.Values;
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
