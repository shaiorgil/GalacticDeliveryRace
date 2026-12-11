using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;

namespace BusinessLogic.BusinessLogicServices
{
    public class RouteService : IRouteService
    {
        private readonly IRouteRepo _routeRepo;
        public RouteService(IRouteRepo routeRepo)
        {
            _routeRepo = routeRepo;
        }

        public bool AddRoute(Route route)
        {
            return _routeRepo.AddRoute(route);
        }

        public IEnumerable<Route> GetAllRoutes()
        {
            return _routeRepo.GetAllRoutes();       
        }

        public Route GetRouteById(long id)
        {
            return _routeRepo.GetRouteById(id);
        }

        public Route? RemoveRoute(long id)
        {
            var route = _routeRepo.RemoveRoute(id);
            if (route == null)
                LogHelper.Log($"Failed to remove route with id {id}. Route doesn't exist");

            return route;
        }

        public bool UpdateRoute(Route route)
        {
            if (_routeRepo.UpdateRoute(route))
            {
                return true;
            }
            else
            {
                LogHelper.Log($"Failed to update route with id {route.Id}. Route doesn't exist");
                return false;
            }
        }
    }
}
