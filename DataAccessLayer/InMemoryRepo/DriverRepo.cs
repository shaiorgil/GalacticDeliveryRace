using GalacticDeliveryRace.DataAccessLayer.Entities;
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

        public bool Add(Driver driver)
        {
            return _fleet.Drivers.TryAdd(driver.DriverId, driver);
        }

        public bool Update(Driver driver)
        {
            if (_fleet.Drivers.ContainsKey(driver.DriverId))
            {
                _fleet.Drivers[driver.DriverId].Name = driver.Name;
                return true;
            }
            else
            {
                return false;
            }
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

        public Driver? GetDriverById(long id)
        {
            _fleet.Drivers.TryGetValue(id, out var driver);
            return driver;
        }
    }
}
