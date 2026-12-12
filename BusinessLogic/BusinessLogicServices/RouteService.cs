using BusinessLogic.BusinessLogicInterfaces;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BusinessLogic.BusinessLogicServices
{
    public class RouteService : IRouteService
    {
        private readonly IRouteRepo _routeRepo;
        private readonly ITripService _tripService;

        public RouteService(IRouteRepo routeRepo, ITripService tripService)
        {
            _routeRepo = routeRepo;
            _tripService = tripService;
        }

        public bool AddRoute(Route route)
        {
            ValidateRouteDetails(route);

            return _routeRepo.AddRoute(route);
        }


        public IEnumerable<Route> GetAllRoutes()
        {
            return _routeRepo.GetAllRoutes();
        }

        public Route? RemoveRoute(long id)
        {
            if (id < 0)
                throw new ArgumentException($"{id} not valid");

            var tripIds = _tripService.GetAllTrips().Where(x => x.routeId == id && x.IsActive == true).ToList();
            if (tripIds != null && tripIds.Count > 0)
                throw new Exception($"Unable to remove a trip with id {id}. Route is used in active trip(s) id:{string.Join(", ", tripIds)}");

            var route = _routeRepo.RemoveRoute(id);
            if (route == null)
                throw new Exception($"Failed to remove route with id {id}. Route doesn't exist");

            return route;
        }

        public bool UpdateRoute(Route route)
        {
            ValidateRouteDetails(route);

            return _routeRepo.UpdateRoute(route);
        }
        private static void ValidateString(string str)
        {
            if (!Regex.IsMatch(str, "^[a-zA-Z0-9]+$"))
                throw new ArgumentException($"{str} has special characters");
        }

        private static void ValidateRouteDetails(Route route)
        {
            ValidateString(route.Name);
            ValidateString(route.Origin);
            ValidateString(route.Destination);
            foreach (var chk in route.Checkpoints)
                ValidateString(chk.Name);
        }
    }
}
