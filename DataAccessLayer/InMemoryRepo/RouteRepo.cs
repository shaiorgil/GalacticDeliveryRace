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

        public Route? GetRouteById(long id)
        {
            _fleet.Routes.TryGetValue(id, out var rout);
            return rout;
        }

        public Route? RemoveRoute(long id)
        {
            _fleet.Routes.Remove(id, out var route);
            return route;
        }

        public bool UpdateRoute(Route route)
        {
            if (_fleet.Routes.ContainsKey(route.Id))
            {
                _fleet.Routes[route.Id].Name = route.Name;
                _fleet.Routes[route.Id].Origin = route.Origin;
                _fleet.Routes[route.Id].Destination= route.Destination;
                _fleet.Routes[route.Id].Checkpoints= route.Checkpoints;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
