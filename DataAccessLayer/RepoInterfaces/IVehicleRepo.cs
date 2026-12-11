using GalacticDeliveryRace.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IVehicleRepo
    {
        IEnumerable<VehicleType> GetAllVehicleTypes();
        IEnumerable<Vehicle> GetAllVehicles();
        Vehicle? GetVehicleById(long id);
        bool AddVehicle(Vehicle vehicle);
        bool UpdateVehicle(Vehicle vehicle);
        Vehicle? RemoveVehicle(long id);

    }
}
