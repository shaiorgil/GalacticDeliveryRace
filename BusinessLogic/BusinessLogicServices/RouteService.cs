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
