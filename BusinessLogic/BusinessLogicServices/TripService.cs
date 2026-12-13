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
        private readonly ITripManager _tripManager;
        public TripService(ITripRepo tripRepo, ITripManager tripManager)
        {
            _tripRepo = tripRepo;
            _tripManager = tripManager;
        }

        public bool StartATrip(Route route, Driver driver, Vehicle vehicle)
        {
            if (route == null)
                throw new ArgumentNullException(nameof(route));
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            var allTrips = GetAllTrips().ToList();
            var driverBusyTrip = allTrips.FirstOrDefault(x => x.IsActive && x.DriverId == driver.DriverId);
            if (driverBusyTrip != null)
                throw new Exception($"Driver id {driver.DriverId} is already busy in trip id {driverBusyTrip.TripId}");

            var vehicleBusyTrip = allTrips.FirstOrDefault(x => x.IsActive && x.VehicleId == vehicle.VehicleId);
            if (vehicleBusyTrip != null)
                throw new Exception($"Vehicle id {vehicle.VehicleId} is already allocated to trip id {vehicleBusyTrip.TripId}");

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

                tripsInfo.Add(new TripExpandedDetailsDto(trip.TripId, trip.IsActive, trip.RouteRec.RouteId, trip.RouteRec.Origin, trip.RouteRec.Destination, currentProgress,
                    trip.RouteRec.Checkpoints.Count(), trip.DriverRec.DriverId, trip.DriverRec.DriverName, trip.VehicleRec.VehicleId, trip.VehicleRec.VehicleTypeName));
            }
            return tripsInfo;
        }

        public Trip? RemoveTrip(long id)
        {
            _tripManager.CancelTrip(id);

            return _tripRepo.RemoveTrip(id);
        }

        public bool AddTripEvent(long tripId, string description, DateTime timeUtc, GalacticEventsEnum ge)
        {
            var te = new TripEvent(description, timeUtc, ge);
            var trip = _tripRepo.GetTripInfoById(tripId);
            if (trip != null && trip.IsActive)
                return _tripRepo.AddTripEvent(tripId, te);

            return false;
        }

        public bool CancelTrip(long id)
        {
            return _tripManager.CancelTrip(id);
        }

        public TripSummarysDto? GetTripSummary(long id)
        {
            var trip = _tripRepo.GetTripInfoById(id);
            if (trip == null)
                return null;

            if (trip.IsActive)
                throw new Exception($"Summary only available for completed trips. Trip {id} is still active");

            var tripEventsNewList = trip.TripEvents.Select(x => new TripEvent(x.Details, x.UTCTime, x.TripEventType)).ToList();
            var tripSummary = new TripSummarysDto(trip.TripId, trip.RouteRec.Origin, trip.RouteRec.Destination, trip.RouteRec.Checkpoints, tripEventsNewList, trip.DriverRec.DriverId, trip.DriverRec.DriverName, trip.VehicleRec.VehicleId, trip.VehicleRec.VehicleTypeName, trip.VehicleRec.CapacityTons);
            return tripSummary;
        }
    }
}
