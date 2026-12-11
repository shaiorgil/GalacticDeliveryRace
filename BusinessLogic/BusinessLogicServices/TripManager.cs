using GalacticDeliveryRace.DataAccessLayer.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicServices
{
    public class TripManager
    {
        private readonly ITripRepo _tripRepo;
        private readonly IRouteRepo _routesRepo;
        private  const int _durationToNextDestSec = 7; // this can be injected or from config. In reality - it comes from the vehicle, not from manager.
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
                if (!_activeTrips.TryRemove(trip.TripId, out var tuple))
                    throw new Exception($"Trip id {trip.TripId} already removed");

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
                var route = _routesRepo.GetRouteById(trip.RouteId);
                if (route == null)
                {
                    _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"No routes for trip id {trip.TripId}", DateTime.UtcNow, GalacticEvents.ErrorOccured));
                    return;
                }

                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip started from: {route.Origin}", DateTime.UtcNow, GalacticEvents.RouteStarted));
                await Task.Delay(TimeSpan.FromSeconds(_durationToNextDestSec), ct);

                foreach (var checkPoint in route.Checkpoints)
                {
                    _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Checkpoint {checkPoint.Name} reached", DateTime.UtcNow, GalacticEvents.CheckpointReached));
                    await Task.Delay(TimeSpan.FromSeconds(_durationToNextDestSec), ct);
                }

                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip finished at: {route.Destination}", DateTime.UtcNow, GalacticEvents.RouteCompleted));
            }
            catch (OperationCanceledException)
            {
                LogHelper.Log("Trip was canceled");
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} was canceled", DateTime.UtcNow, GalacticEvents.TripCanceled));
            }
            catch (Exception e)
            {
                LogHelper.Log("An error has occured with trip");
                _tripRepo.AddTripEvent(trip.TripId, new TripEvent($"Trip id {trip.TripId} had an issue {e.Message}", DateTime.UtcNow, GalacticEvents.ErrorOccured));
            }
        }
    }
}
