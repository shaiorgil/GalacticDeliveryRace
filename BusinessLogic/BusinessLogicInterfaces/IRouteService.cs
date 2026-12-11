using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IRouteService
    {
        IEnumerable<Route> GetAllRoutes();
        bool AddRoute(Route route);
        bool UpdateRoute(Route route);
        Route? RemoveRoute(long id);
    }
}
