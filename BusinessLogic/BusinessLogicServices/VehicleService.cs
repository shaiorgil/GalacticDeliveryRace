using BusinessLogic.BusinessLogicInterfaces;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;

namespace BusinessLogic.BusinessLogicServices
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepo _vehicleRepo;
        private readonly ITripService _tripService;

        public VehicleService(IVehicleRepo vehicleRepo, ITripService tripService)
        {
            _vehicleRepo = vehicleRepo;
            _tripService = tripService;
        }

        public void AddVehicle(long id, string vehicleType)
        {
            VehicleType type = ValidateVehicleData(id, vehicleType);

            var vehicle = new Vehicle(id, type);
            if (!_vehicleRepo.AddVehicle(vehicle))
                throw new Exception($"Failed to add vehicle, id {id} already exists");
        }

        private VehicleType ValidateVehicleData(long id, string vehicleType)
        {
            if (id < 0)
                throw new ArgumentException($"{id} not valid");

            var type = _vehicleRepo.GetAllVehicleTypes().FirstOrDefault(x => x.TypeName.Equals(vehicleType, StringComparison.OrdinalIgnoreCase));
            if (type == null)
                throw new ArgumentException($"Unsupported Vehicle Type {vehicleType}");

            return type;
        }

        public IEnumerable<Vehicle> GetAllVehicles()
        {
            return _vehicleRepo.GetAllVehicles();
        }

        public IEnumerable<VehicleType> GetAllVehicleTypes()
        {
            return _vehicleRepo.GetAllVehicleTypes();
        }

        public bool RemoveVehicle(long id)
        {
            if (id < 0)
                throw new ArgumentException($"{id} not valid");

            var tripIds = _tripService.GetAllTrips().Where(x => x.VehicleId == id && x.IsActive == true).ToList();
            if (tripIds != null && tripIds.Count() > 0)
                throw new Exception($"Unable to remove vehicle with id {id}. Vehicle in active trip(s) id:{string.Join(", ", tripIds)}");

            var vehicle = _vehicleRepo.RemoveVehicle(id);
            if (vehicle == null)
                throw new Exception($"Failed to remove vehicle with id {id}. Vehicle doesn't exist");

            return vehicle != null;
        }

        public bool UpdateVehicle(long id, string vehicleType)
        {
            VehicleType type = ValidateVehicleData(id, vehicleType);

            var vehicle = new Vehicle(id, type);
            return _vehicleRepo.UpdateVehicle(vehicle);
        }
    }
}
