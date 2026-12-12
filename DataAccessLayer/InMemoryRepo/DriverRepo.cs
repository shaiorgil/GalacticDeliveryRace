using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class DriverRepo : IDriverRepo
    {
        private readonly InMemoryFleet _fleet;
        public DriverRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }

        public bool AddDriver(Driver driver)
        {
            return _fleet.Drivers.TryAdd(driver.DriverId, driver);
        }

        public bool Update(long id, string name)
        {
            if (_fleet.Drivers.ContainsKey(id))
            {
                _fleet.Drivers[id].Name = name;
                return true;
            }
            else
            {
                return false;
            }
        }

        public Driver? GetDriverById(long id)
        {
            _fleet.Drivers.TryGetValue(id, out var driver);
            return driver;
        }

        public IEnumerable<Driver> GetAllDrivers()
        {
            return _fleet.Drivers.Values;
        }

        public Driver? Remove(long id)
        {
            _fleet.Drivers.Remove(id, out var driver);
            return driver;
        }
    }
}
