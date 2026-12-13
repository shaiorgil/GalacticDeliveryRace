using Common.Entities;
namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IVehicleService
    {
        IEnumerable<VehicleType> GetAllVehicleTypes();
        IEnumerable<Vehicle> GetAllVehicles();
        void AddVehicle(long id, string vehicleType);
        bool UpdateVehicle(long id, string vehicleType);
        bool RemoveVehicle(long id);
    }
}
