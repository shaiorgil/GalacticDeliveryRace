using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.Dtos;
using Common.Entities;
using Common.Entities.SnapshotRecords;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;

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

        public bool StartATrip(Route route, Driver driver, Vehicle vehicle)
        {
            var trip = new Trip(RouteSnapshot.From(route), DriverSnapshot.From(driver), VehicleSnapshot.From(vehicle));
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
            var trips = _tripRepo.GetAllTrips().ToList();
            foreach (var trip in trips)
            {
                var currentProgress = trip.TripEvents.Where(x => x.TripEventType == GalacticEventsEnum.CheckpointReached || x.TripEventType == GalacticEventsEnum.RouteCompleted).Count() + 1; //always counting "origin"

                tripsInfo.Add(new TripExpandedDetailsDto(trip.TripId, trip.IsActive, trip.RouteRec.Origin, trip.RouteRec.Destination, currentProgress, 
                    trip.RouteRec.Checkpoints.Count(), trip.DriverRec.DriverName, trip.VehicleRec.VehicleId, trip.VehicleRec.VehicleTypeNAme));
            }
            return tripsInfo;
        }

        public Trip? RemoveTrip(long id)
        {
            if (!_tripManager.CancelTrip(id))
                return null;

            var trip = _tripRepo.RemoveTrip(id);
            if (trip == null)
                LogHelper.Log($"Failed to remove trip with id {id}. Trip doesn't exist");

            return trip;
        }

        public bool AddTripEvent(long tripId, string description, DateTime timeUtc, GalacticEventsEnum ge)
        {
            var te = new TripEvent(description, timeUtc, ge);
            var trip = _tripRepo.GetTripInfoById(tripId);
            if (trip != null && !trip.IsActive)
                return _tripRepo.AddTripEvent(tripId, te);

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
