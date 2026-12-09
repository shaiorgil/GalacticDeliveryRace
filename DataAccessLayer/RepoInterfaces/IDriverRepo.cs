using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IDriverRepo
    {
         bool Add(Driver driver);
         bool Update(Driver driver);
         Driver Remove(long id);
        IDictionary<long, Driver> GetAllDrivers();
    }
}
