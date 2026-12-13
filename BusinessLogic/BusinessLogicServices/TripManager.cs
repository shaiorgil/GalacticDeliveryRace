using BusinessLogic.BusinessLogicInterfaces;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System.Collections.Concurrent;

namespace BusinessLogic.BusinessLogicServices
{
    public class TripManager : ITripManager
    {
        private readonly ITripRepo _tripRepo;
        private readonly TimeProvider _timeProvider;
        private readonly TimeSpan _duration;
        private readonly ConcurrentDictionary<long, (Task, CancellationTokenSource)> _activeTrips = new ConcurrentDictionary<long, (Task, CancellationTokenSource)>();
        public TripManager(ITripRepo tripRepo, TimeProvider timeProvider, TimeSpan duration)
        {
            _tripRepo = tripRepo;
            _timeProvider = timeProvider;
            _duration = duration;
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
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip started from: {trip.RouteRec.Origin}", _timeProvider.GetUtcNow().UtcDateTime, GalacticEventsEnum.RouteStarted));
                await Task.Delay(_duration, _timeProvider, ct);

                foreach (var checkPoint in trip.RouteRec.Checkpoints)
                {
                    _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Checkpoint {checkPoint.Name} reached", _timeProvider.GetUtcNow().UtcDateTime, GalacticEventsEnum.CheckpointReached));
                    await Task.Delay(_duration, _timeProvider, ct);
                }

                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip finished at: {trip.RouteRec.Destination}", _timeProvider.GetUtcNow().UtcDateTime, GalacticEventsEnum.RouteCompleted));
            }
            catch (OperationCanceledException)
            {
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} was canceled", _timeProvider.GetUtcNow().UtcDateTime, GalacticEventsEnum.TripCanceled));
            }
            catch (Exception e)
            {
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} had an issue {e.Message}", _timeProvider.GetUtcNow().UtcDateTime, GalacticEventsEnum.ErrorOccured));
            }
        }
    }
}
