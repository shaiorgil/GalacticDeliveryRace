using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IVehicleService
    {
        IEnumerable<VehicleType> GetAllVehicleTypes();
        IEnumerable<Vehicle> GetAllVehicles();
        bool AddVehicle(Vehicle vehicle);
        bool UpdateVehicle(Vehicle vehicle);
        bool RemoveVehicle(long id);
    }
}
