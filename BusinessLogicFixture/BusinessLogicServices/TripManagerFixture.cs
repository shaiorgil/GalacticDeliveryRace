using BusinessLogic.BusinessLogicServices;
using Common.Entities;
using Common.Entities.SnapshotRecords;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicFixture.BusinessLogicServices
{
    public class TripManagerFixture
    {

        private static readonly TimeSpan _duration = TimeSpan.FromSeconds(2);
        private readonly ITripRepo _tripRepo = Substitute.For<ITripRepo>();
        private readonly FakeTimeProvider _timeProvider = new FakeTimeProvider();
        private readonly ConcurrentQueue<TripEvent> _events = new ConcurrentQueue<TripEvent>();

        public TripManagerFixture()
        {
            _tripRepo.AddTripEvent(Arg.Any<long>(), Arg.Do<TripEvent>(e => _events.Enqueue(e))).Returns(true);
        }

        [Fact]
        public async Task StartATripRaisesEventsInOrder()
        {
            var manager = InstantManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1, "Moon", "Sun"));
            await ended;

            Assert.Equal(new[] { GalacticEventsEnum.RouteStarted, GalacticEventsEnum.CheckpointReached, GalacticEventsEnum.CheckpointReached, GalacticEventsEnum.RouteCompleted }, EventTypes());
        }

        [Fact]
        public async Task StartATripEventDetailsNameOfStops()
        {
            var manager = InstantManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1, "Moon"));
            await ended;

            var details = _events.Select(e => e.Details).ToArray();
            Assert.Contains("Earth", details[0]);
            Assert.Contains("Moon", details[1]);
            Assert.Contains("Mars", details[2]);


            Assert.Equal(new[] { GalacticEventsEnum.RouteStarted, GalacticEventsEnum.CheckpointReached, GalacticEventsEnum.RouteCompleted }, EventTypes());
        }

        [Fact]
        public async Task StartATripNoCheclpoints()
        {
            var manager = InstantManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1));
            await ended;

            Assert.Equal(new[] { GalacticEventsEnum.RouteStarted, GalacticEventsEnum.RouteCompleted }, EventTypes());
        }


        [Fact]
        public async Task WaitUNtilNotActive()
        {
            var manager = InstantManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1, "Moon"));
            await ended;

            _tripRepo.Received(1).MarkNotActive(1);
            await WaitUntil(() => !manager.IsActive(1));
        }

        [Fact]
        public void IsActiveTrueWhileRunning()
        {
            var manager = PauseManager();
            manager.StartTrip(CreateTrip(1, "Moon"));

            Assert.True(manager.IsActive(1));
        }

        [Fact]
        public async Task CancelRunningTripsRaiseCancelation()
        {
            var manager = PauseManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1, "Moon", "Sun"));

            Assert.True(manager.CancelTrip(1));
            await ended;
            Assert.Equal(new[] { GalacticEventsEnum.RouteStarted, GalacticEventsEnum.TripCanceled }, EventTypes());
            Assert.DoesNotContain(GalacticEventsEnum.RouteCompleted, EventTypes());
        }

        [Fact]
        public async Task CancelFinishedTripReturnsFalse()
        {
            var manager = InstantManager();
            var ended = TripEnded(1);

            manager.StartTrip(CreateTrip(1, "Moon"));
            await ended;
            await WaitUntil(() => !manager.IsActive(1));

            Assert.False(manager.CancelTrip(1));
        }

        [Fact]
        public void ManyTripsStarted()
        {
            var manager = PauseManager();
            Parallel.For(1, 101, i => manager.StartTrip(CreateTrip(i, "Moon")));
            Assert.All(Enumerable.Range(1, 100), i => Assert.True(manager.IsActive(i)));
        }

        private TripManager InstantManager()
        {
            return new TripManager(_tripRepo, TimeProvider.System, TimeSpan.Zero);
        }

        private TripManager PauseManager()
        {
            return new TripManager(_tripRepo, _timeProvider, _duration);
        }

        private static Trip CreateTrip(long id, params string[] checkpoints)
        {
            return new Trip(new RouteSnapshot(10, "route1", "Earth", "Mars", checkpoints.Select(c => new Checkpoint(c)).ToList()),
                new DriverSnapshot(20, "Shai"), new VehicleSnapshot(30, "RocketVan", 200))
            { TripId = id };
        }

        private GalacticEventsEnum[] EventTypes() => _events.Select(e => e.TripEventType).ToArray();

        private Task TripEnded(long id)
        {
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _tripRepo.When(r => r.MarkNotActive(id)).Do(_ => tcs.TrySetResult());
            return tcs.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }

        private static async Task WaitUntil(Func<bool> condition, Action? step = null)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (!condition())
            {
                if (DateTime.UtcNow > deadline)
                    throw new TimeoutException("Condition not met");

                step?.Invoke();
                await Task.Delay(10);
            }
        }
    }
}
