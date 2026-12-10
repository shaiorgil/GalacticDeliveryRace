using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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
