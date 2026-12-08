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
                Log("Failed to add user, ID already exists");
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

        public void Log(string text)
        {
            Console.WriteLine($"{DateTime.UtcNow}(UTC) BL log: {text}");
        }
    }
}
