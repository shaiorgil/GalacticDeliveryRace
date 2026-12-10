using BusinessLogic.BusinessLogicInterfaces;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace BusinessLogic.BusinessLogicServices
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepo _vehicleRepo;
        public VehicleService(IVehicleRepo vehicleRepo)
        {
            _vehicleRepo = vehicleRepo;
        }

        public bool AddVehicle(Vehicle vehicle)
        {
            if (_vehicleRepo.AddVehicle(vehicle))
            {
                return true;
            }
            else
            {
                DalHelper.Log("Failed to add vehicle, ID already exists");
                return false;
            }
        }

        public IEnumerable<Vehicle> GetAllVehicles()
        {
            return _vehicleRepo.GetAllVehicles();        }

        public IEnumerable<VehicleType> GetAllVehicleTypes()
        {
            return _vehicleRepo.GetAllVehicleTypes();
        }

        public bool RemoveVehicle(long id)
        {
            var vehicle = _vehicleRepo.RemoveVehicle(id);
            if (vehicle == null)
                DalHelper.Log($"Failed to remove vehicle with id {id}. Vehicle doesn't exist");

            return vehicle != null;
        }

        public bool UpdateVehicle(Vehicle vehicle)
        {
            if (_vehicleRepo.UpdateVehicle(vehicle))
            {
                return true;
            }
            else
            {
                DalHelper.Log($"Failed to update vehicle with id {vehicle.VehicleId}. Vehicle doesn't exist");
                return false;
            }
        }
    }
}
