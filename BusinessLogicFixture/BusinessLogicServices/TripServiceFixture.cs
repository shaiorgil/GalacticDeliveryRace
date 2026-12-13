using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.BusinessLogicServices;
using BusinessLogic.Dtos;
using Common.Entities;
using Common.Entities.SnapshotRecords;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicFixture.BusinessLogicServices
{
    public class TripServiceFixture
    {
        private readonly ITripRepo _tripRepo = Substitute.For<ITripRepo>();
        private readonly ITripService _tripService;
        private readonly ITripManager _tripManager = Substitute.For<ITripManager>();


        public TripServiceFixture()
        {
            _tripService = new TripService(_tripRepo, _tripManager);
        }

        [Fact]
        public void StartATripHappyPath()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1,new VehicleType("HoverTrack", 500));

            _tripRepo.AddTrip(Arg.Any<Trip>()).Returns(true);
            var res = _tripService.StartATrip(route, driver, vehicle);

            Assert.True(res);
        }

        [Fact]
        public void StartATripFailureExpected()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));

            _tripRepo.AddTrip(Arg.Any<Trip>()).Returns(false);
            var res = _tripService.StartATrip(route, driver, vehicle);

            Assert.False(res);
        }

        [Fact]
        public void StartATripNullRouteException()
        {
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));
            Assert.Throws<ArgumentNullException>(() => _tripService.StartATrip(null, driver, vehicle));
        }

        [Fact]
        public void StartATripNullDriverException()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));
            Assert.Throws<ArgumentNullException>(() => _tripService.StartATrip(route, null, vehicle));

        }

        [Fact]
        public void StartATripNullVehicleException()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            Assert.Throws<ArgumentNullException>(() => _tripService.StartATrip(route, driver, null));
        }

        [Fact]
        public void StartATripBusyDriverException()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));

            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(1, "driver1");
            var vehicle2 = new VehicleSnapshot(2, "HoverTrack", 500);

            var trip = new Trip(route2, driver2, vehicle2);
            trip.IsActive = true;

            _tripRepo.GetAllTrips().Returns(new List<Trip>() { trip });

            var exRes = Assert.Throws<Exception>(() => _tripService.StartATrip(route, driver, vehicle));
            Assert.Contains("is already busy in trip", exRes.Message);
        }

        [Fact]
        public void StartATripNotBusyDriverHappy()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));

            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(1, "driver1");
            var vehicle2 = new VehicleSnapshot(2, "HoverTrack", 500);

            var trip = new Trip(route2, driver2, vehicle2);
            trip.IsActive = false;

            _tripRepo.AddTrip(Arg.Any<Trip>()).Returns(true);

            _tripRepo.GetAllTrips().Returns(new List<Trip>() { trip });
            var res = _tripService.StartATrip(route, driver, vehicle);
            Assert.True(res);
        }

        [Fact]
        public void StartATripBusyVehicleException()
        {
            var route = new Route("route1", "origin1", "destination1", new List<Checkpoint>());
            var driver = new Driver(1, "driver1");
            var vehicle = new Vehicle(1, new VehicleType("HoverTrack", 500));

            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(2, "driver2");
            var vehicle2 = new VehicleSnapshot(1, "HoverTrack", 500);

            var trip = new Trip(route2, driver2, vehicle2);
            trip.IsActive = true;

            _tripRepo.GetAllTrips().Returns(new List<Trip>() { trip });

            var exRes = Assert.Throws<Exception>(() => _tripService.StartATrip(route, driver, vehicle));
            Assert.Contains("is already allocated to trip", exRes.Message);
        }

        [Fact]
        public void AddTripEventToActiveTrip()
        {
            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(2, "driver2");
            var vehicle2 = new VehicleSnapshot(1, "HoverTrack", 500);

            var trip = new Trip(route2, driver2, vehicle2);
            trip.IsActive = true;
            _tripRepo.GetTripInfoById(3).Returns(trip);
            _tripRepo.AddTripEvent(Arg.Any<long>(), Arg.Any<TripEvent>()).Returns(true);
            var res = _tripService.AddTripEvent(3, "Napping event", DateTime.UtcNow, GalacticEventsEnum.NewZealandCrewBreak);

            Assert.True(res);
        }

        [Fact]
        public void AddTripEventToNotActiveTripExcewptFailure()
        {
            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(2, "driver2");
            var vehicle2 = new VehicleSnapshot(1, "HoverTrack", 500);

            var trip = new Trip(route2, driver2, vehicle2);
            trip.IsActive = false;
            _tripRepo.GetTripInfoById(3).Returns(trip);
            _tripRepo.AddTripEvent(Arg.Any<long>(), Arg.Any<TripEvent>()).Returns(true);
            var res = _tripService.AddTripEvent(3, "Napping event", DateTime.UtcNow, GalacticEventsEnum.NewZealandCrewBreak);

            Assert.False(res);
        }

        [Fact]
        public void AddTripEvenNullTripExpecFailure()
        {
            var route2 = new RouteSnapshot(2, "route2", "origin2", "destination2", new List<Checkpoint>());
            var driver2 = new DriverSnapshot(2, "driver2");
            var vehicle2 = new VehicleSnapshot(1, "HoverTrack", 500);

           // var trip = new Trip(route2, driver2, vehicle2);
          //  trip.IsActive = false;
            _tripRepo.GetTripInfoById(3).Returns((Trip?)null);
            _tripRepo.AddTripEvent(Arg.Any<long>(), Arg.Any<TripEvent>()).Returns(true);
            var res = _tripService.AddTripEvent(3, "Napping event", DateTime.UtcNow, GalacticEventsEnum.NewZealandCrewBreak);

            Assert.False(res);
        }
    }
}
