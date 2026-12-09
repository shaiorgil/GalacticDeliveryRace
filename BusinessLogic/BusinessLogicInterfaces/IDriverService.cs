using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IDriverService
    {
        bool Add(Driver driver);
        bool Update(Driver driver);
        Driver Remove(long id);
        IDictionary<long, Driver> GetAllDrivers();
    }
}
