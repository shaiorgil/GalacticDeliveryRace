using BusinessLogic.BusinessLogicInterfaces;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

namespace BusinessLogic.BusinessLogicServices
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepo _driverRepo;
        private readonly ITripService _tripService;
        public DriverService(IDriverRepo driverRepo, ITripService tripService)
        {
            _driverRepo = driverRepo;
            _tripService = tripService;
        }
        public void Add(long id, string name)
        {
            ValidateInput(id, name);

            if (!_driverRepo.AddDriver(new Driver(id, name)))
                throw new Exception($"Failed to add driver, id {id} already exists");
        }

        public bool Update(long id, string name)
        {
            ValidateInput(id, name);

            return _driverRepo.Update(id, name);
        }

        public IEnumerable<Driver> GetAllDrivers()
        {
            return _driverRepo.GetAllDrivers();
        }

        public Driver? Remove(long id)
        {
            if (id < 0)
                throw new ArgumentException($"{id} not valid");

            var tripIds = _tripService.GetAllTrips().Where(x => x.DriverId == id && x.IsActive == true).ToList();
            if (tripIds != null && tripIds.Count() > 0)
                throw new Exception($"Unable to remove driver with id {id}. Driver in active trip(s) id:{string.Join(", ", tripIds)}");

            var driver = _driverRepo.Remove(id);
            if (driver == null)
                throw new Exception($"Failed to remove driver with id {id}. Driver doesn't exist");

            return driver;
        }
        private static void ValidateInput(long id, string name)
        {
            if (!Regex.IsMatch(name, "^[a-zA-Z0-9]+$"))
                throw new ArgumentException($"{name} has special characters");

            if (id < 0)
                throw new ArgumentException($"{id} not valid");
        }
    }
}
