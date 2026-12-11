using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.Dtos;
using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicServices
{
    public class TripService : ITripService
    {
        private readonly ITripRepo _tripRepo;
        private readonly TripManager _tripManager;
        private readonly IDriverRepo _driverRepo;
        private readonly IRouteRepo _routeRepo;
        private readonly IVehicleRepo _vehicleRepo;

        public TripService(ITripRepo tripRepo, TripManager tripManager, IDriverRepo driverRepo, IRouteRepo routeRepo, IVehicleRepo vehicleRepo)
        {
            _tripRepo = tripRepo;
            _tripManager = tripManager;
            _driverRepo = driverRepo;
            _routeRepo = routeRepo;
            _vehicleRepo = vehicleRepo;
        }

        public bool StartATrip(Trip trip)
        {
            if (_tripRepo.AddTrip(trip))
            {
                _tripManager.StartTrip(trip);
                return true;
            }

            return false;
        }

        public IEnumerable<TripExpandedDetailsDto> GetAllTrips()
        {
            var tripsInfo = new List<TripExpandedDetailsDto>();
            var trips = _tripRepo.GetAllTrips();
            var routes = _routeRepo.GetAllRoutes().ToDictionary(r => r.Id);
            var drivers = _driverRepo.GetAllDrivers().ToDictionary(d => d.DriverId);
            var vehicles = _vehicleRepo.GetAllVehicles().ToDictionary(v => v.VehicleId);
            foreach (var trip in trips)
            {
                tripsInfo.Add(new TripExpandedDetailsDto(trip.TripId, trip.IsActive, routes[trip.RouteId].Origin, routes[trip.RouteId].Destination, routes[trip.RouteId].Checkpoints.Count(),
                    drivers[trip.DriverId].Name, trip.VehicleId, vehicles[trip.VehicleId].Type.TypeName));
            }
            return tripsInfo;
        }

        //public TripExpandedDetailsDto GetTripInfoById(long tripId)
        //{
        //    var trip = _tripRepo.GetTripInfoById(tripId);
        //    if (trip == null)
        //        return null;

        //    var driver = _driverRepo.GetDriverById(trip.DriverId);
        //    var vehicle = _vehicleRepo.GetVehicleById(trip.VehicleId);
        //    var route = _routeRepo.GetRouteById(trip.RouteId);
        //    return new TripExpandedDetailsDto(tripId, route?.Origin ?? "Origin not found", route?.Destination ?? "Destination not found", 
        //        driver?.Name ?? "Driver not found" , trip.VehicleId, vehicle?.Type.TypeName ?? "Vehicle not found");      

        //}

        public Trip? Remove(long id)
        {
            throw new NotImplementedException();
        }

        public bool AddTripEvent(long tripId, TripEvent e)
        {
            var trip = _tripRepo.GetTripInfoById(tripId);
            if (trip != null && !trip.IsActive)
                return _tripRepo.AddTripEvent(tripId, e);

            return false;
        }

        public bool CancelTrip(long id)
        {
            var trip = _tripRepo.GetTripInfoById(id);
            if (trip != null && !trip.IsActive)
                return false;

            return _tripManager.CancelTrip(id);
        }
    }
}
