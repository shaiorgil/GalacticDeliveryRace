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
                RepoHelper.Log($"Error adding driver {driver.Name}. Details: {e.Message}");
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
                    RepoHelper.Log($"Driver with id {driver.DriverId} doesn't exist");
                    return false;
                }

            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error updating driver {driver.Name}. Details: {e.Message}");
                return false;
            }
        }

        public IDictionary<long, Driver> GetAllDrivers()
        {
            try
            {
                return _fleet.Drivers;
            }
            catch
            {
                RepoHelper.Log("Failed to get all drivers");
                return new Dictionary<long, Driver>();
            }
        }

        public Driver Remove(long id)
        {
            try
            {
                Driver driver;
                if (_fleet.Drivers.ContainsKey(id))         //not "logging" success to keep console\log clean
                {
                    driver = _fleet.Drivers[id];
                    _fleet.Drivers.Remove(id);
                    return driver;
                }
                else
                {
                    RepoHelper.Log($"Failed to remove. Driver with id {id} doesn't exist");
                }
                return null;
            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error removing driver {id}. Details: {e.Message}");
                return null;
            }
        }
    }
}
