using DataAccessLayer;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class DriverRepo : IDriverRepo
    {
        private readonly InMemoryFleet _fleet;
        public DriverRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }

        public bool Add(Driver driver)
        {
            try
            {
                return _fleet.Drivers.TryAdd(driver.DriverId, driver);
            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error adding Driver {driver.Name}. Details: {e.Message}");
                return false;
            }
        }

        public bool Update(Driver driver)
        {
            try
            {
                if (_fleet.Drivers.ContainsKey(driver.DriverId))
                {
                    _fleet.Drivers[driver.DriverId].Name = driver.Name; //not "logging" success to keep console\log clean
                    return true;
                }
                else
                {
                    RepoHelper.Log($"Driver with ID {driver.DriverId} doesn't exist");
                    return false;
                }
                
            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error updating Driver {driver.Name}. Details: {e.Message}");
                return false;
            }
        }

        public IEnumerable<Driver> GetAllDrivers()
        {
            throw new NotImplementedException();
        }

        public bool Remove(long id)
        {
            throw new NotImplementedException();
        }
    }
}
