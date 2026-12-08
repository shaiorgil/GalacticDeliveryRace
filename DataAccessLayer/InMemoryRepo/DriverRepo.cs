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
                Console.WriteLine($"Error adding Driver {driver.Name}. Details: {e.Message}"); // this would be in a log file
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

        public bool Update(Driver driver)
        {
            throw new NotImplementedException();
        }
    }
}
