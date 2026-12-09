using DataAccessLayer;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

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
            try
            {
                return _fleet.Vehicles.TryAdd(vehicle.VehicleId, vehicle);
            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error adding vehicle with id {vehicle.VehicleId}. Details: {e.Message}");
                return false;
            }
        }

        public IEnumerable<VehicleType> GetAllVehicleTypes()
        {
            return _fleet.VehicleTypes;
        }

    }
}
