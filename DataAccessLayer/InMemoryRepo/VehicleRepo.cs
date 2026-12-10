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

        public IEnumerable<Vehicle> GetAllVehicles()
        {
            try
            {
                return _fleet.Vehicles.Values;
            }
            catch
            {
                RepoHelper.Log("Failed to get all vehicles");
                return Enumerable.Empty<Vehicle>();
            }
        }

        public IEnumerable<VehicleType> GetAllVehicleTypes()
        {
            return _fleet.VehicleTypes;
        }

        public bool RemoveVehicle(long id)
        {
            try
            {
                Vehicle vehicle;
                if (_fleet.Vehicles.ContainsKey(id))         //not "logging" success to keep console\log clean
                {
                    vehicle = _fleet.Vehicles[id];
                    _fleet.Vehicles.Remove(id);
                    return true;
                }
                else
                {
                    RepoHelper.Log($"Failed to remove. Vehicle with id {id} doesn't exist");
                }
                return false;
            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error removing vehicle {id}. Details: {e.Message}");
                return false;
            }
        }

        public bool UpdateVehicle(Vehicle vehicle)
        {
            try
            {
                if (_fleet.Vehicles.ContainsKey(vehicle.VehicleId))
                {
                    _fleet.Vehicles[vehicle.VehicleId].Type = vehicle.Type; //not "logging" success to keep console\log clean
                    return true;
                }
                else
                {
                    RepoHelper.Log($"Vehicle with id {vehicle.VehicleId} doesn't exist");
                    return false;
                }

            }
            catch (Exception e)
            {
                RepoHelper.Log($"Error updating vehicle {vehicle.VehicleId}. Details: {e.Message}");
                return false;
            }
        }
    }
}
