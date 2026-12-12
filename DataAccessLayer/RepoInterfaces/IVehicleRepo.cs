using Common.Entities;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IVehicleRepo
    {
        IEnumerable<VehicleType> GetAllVehicleTypes();
        IEnumerable<Vehicle> GetAllVehicles();
        bool AddVehicle(Vehicle vehicle);
        bool UpdateVehicle(Vehicle vehicle);
        Vehicle? RemoveVehicle(long id);

    }
}
