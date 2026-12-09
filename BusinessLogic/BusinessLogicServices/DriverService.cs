using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace BusinessLogic.BusinessLogicServices
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepo _driverRepo;
        public DriverService(IDriverRepo driverRepo)
        {
            _driverRepo = driverRepo;
        }
        public bool Add(Driver driver)
        {
            if (_driverRepo.Add(driver))
            {
                return true;
            }
            else
            {
                Log("Failed to add driver, ID already exists");
                return false;
            }
        }

        public bool Update(Driver driver)
        {
            if (_driverRepo.Update(driver))
            {
                return true;
            }
            else
            {
                Log($"Failed to update driver with id {driver.DriverId}. Driver doesn't exist");
                return false;
            }
        }

        public IDictionary<long, Driver> GetAllDrivers()
        {
            return _driverRepo.GetAllDrivers();
        }

        public Driver Remove(long id)
        {
            var driver = _driverRepo.Remove(id);
            if (driver == null)
                Log($"Failed to remove driver with id {id}. Driver doesn't exist");

            return driver;
        }

        public void Log(string text)
        {
            Console.WriteLine($"{DateTime.UtcNow}(UTC) BL  log: {text}");
        }
    }
}
