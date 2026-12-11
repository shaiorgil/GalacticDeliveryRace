using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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
