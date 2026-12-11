using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;

namespace GalacticDeliveryRace.DataAccessLayer.InMemoryRepo
{
    public class VehicleRepo : IVehicleRepo
    {
        private readonly InMemoryFleet _fleet;
        public VehicleRepo(InMemoryFleet fleet)
        {
            _fleet = fleet;
        }

        public bool AddVehicle(Vehicle vehicle)
        {
            return _fleet.Vehicles.TryAdd(vehicle.VehicleId, vehicle);
        }

        public IEnumerable<Vehicle> GetAllVehicles()
        {
            return _fleet.Vehicles.Values;
        }

        public IEnumerable<VehicleType> GetAllVehicleTypes()
        {
            return _fleet.VehicleTypes;
        }

        public Vehicle? GetVehicleById(long id)
        {
            _fleet.Vehicles.TryGetValue(id, out var vehicle);
            return vehicle;
        }

        public Vehicle? RemoveVehicle(long id)
        {
            _fleet.Vehicles.Remove(id, out var vehicle);
            return vehicle;
        }

        public bool UpdateVehicle(Vehicle vehicle)
        {
            if (_fleet.Vehicles.ContainsKey(vehicle.VehicleId))
            {
                _fleet.Vehicles[vehicle.VehicleId].Type = vehicle.Type;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
