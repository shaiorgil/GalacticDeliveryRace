using BusinessLogic.BusinessLogicInterfaces;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System.Collections.Concurrent;

namespace BusinessLogic.BusinessLogicServices
{
    public class TripManager : ITripManager
    {
        private readonly ITripRepo _tripRepo;
        private readonly IRouteRepo _routesRepo;
        private const int _durationToNextDestSec = 7; // 7 seconds. this can be injected or from config. In reality - it comes from the vehicle, not from manager.
        private readonly ConcurrentDictionary<long, (Task, CancellationTokenSource)> _activeTrips = new ConcurrentDictionary<long, (Task, CancellationTokenSource)>();
        public TripManager(ITripRepo tripRepo, IRouteRepo routesRepo)
        {
            _tripRepo = tripRepo;
            _routesRepo = routesRepo;
        }

        public bool IsActive(long tripId)
        {
            return _activeTrips.ContainsKey(tripId);
        }

        public void StartTrip(Trip trip)
        {
            var cts = new CancellationTokenSource();

            var task = Task.Run(() => RunAsync(trip, cts.Token));

            if (!_activeTrips.TryAdd(trip.TripId, (task, cts)))
                throw new Exception($"Trip id {trip.TripId} already in progress");

            task.ContinueWith(_ =>
            {
                _activeTrips.TryRemove(trip.TripId, out var tuple);

                _tripRepo.MarkNotActive(trip.TripId);
                tuple.Item2.Dispose();
            });
        }

        public bool CancelTrip(long tripId)
        {
            if (_activeTrips.TryGetValue(tripId, out var trip) && !trip.Item2.IsCancellationRequested)
            {
                trip.Item2.Cancel();
                return true;
            }
            else
                return false;
        }

        private async Task RunAsync(Trip trip, CancellationToken ct)
        {
            try
            {

                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip started from: {trip.RouteRec.Origin}", DateTime.UtcNow, GalacticEventsEnum.RouteStarted));
                await Task.Delay(TimeSpan.FromSeconds(_durationToNextDestSec), ct);

                foreach (var checkPoint in trip.RouteRec.Checkpoints)
                {
                    _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Checkpoint {checkPoint.Name} reached", DateTime.UtcNow, GalacticEventsEnum.CheckpointReached));
                    await Task.Delay(TimeSpan.FromSeconds(_durationToNextDestSec), ct);
                }

                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip finished at: {trip.RouteRec.Destination}", DateTime.UtcNow, GalacticEventsEnum.RouteCompleted));
            }
            catch (OperationCanceledException)
            {
               // LogHelper.Log("Trip was canceled");
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} was canceled", DateTime.UtcNow, GalacticEventsEnum.TripCanceled));
            }
            catch (Exception e)
            {
                //LogHelper.Log("An error has occured with trip");
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} had an issue {e.Message}", DateTime.UtcNow, GalacticEventsEnum.ErrorOccured));
            }
        }
    }
}
