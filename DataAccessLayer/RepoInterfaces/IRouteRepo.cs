using Common.Entities;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IRouteRepo
    {
        IEnumerable<Route> GetAllRoutes();
        bool AddRoute(Route route);
        bool UpdateRoute(Route route);
        Route? RemoveRoute(long id);
    }
}
