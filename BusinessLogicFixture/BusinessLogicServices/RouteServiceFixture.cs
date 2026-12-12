using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.BusinessLogicServices;
using BusinessLogic.Dtos;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using NSubstitute;

namespace BusinessLogicFixture.BusinessLogicServices
{
    public class RouteServiceFixture
    {

        //Route? RemoveRoute(long id);

        private readonly IRouteService _routeService;
        private readonly IRouteRepo _routeRepo = Substitute.For<IRouteRepo>();
        private readonly ITripService _tripService = Substitute.For<ITripService>();


        public RouteServiceFixture()
        {
            _routeService = new RouteService(_routeRepo, _tripService);
        }

        [Fact]
        public void AddRouteHappyPath()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(true);
            var res = _routeService.AddRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>()));

            Assert.True(res);
        }

        [Fact]
        public void AddRouteFailureExpected()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(false);
            var res = _routeService.AddRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>()));
            Assert.False(res);

        }


        [Fact]
        public void AddBadRouteNameFailureExpected()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.AddRoute(new Route("name1!", "origin1", "destination1", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void AddBadRouteOriginFailureExpected()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.AddRoute(new Route("name1", "origin1!", "destination1", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void AddBadRouteDestinationFailureExpected()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.AddRoute(new Route("name1", "origin1", "destination1!", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void AddBadRouteCheckpointNameFailureExpected()
        {
            _routeRepo.AddRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.AddRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>() { new Checkpoint("badNAme!") })));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateRouteHappyPath()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(true);
            var res = _routeService.UpdateRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>()));

            Assert.True(res);
        }

        [Fact]
        public void UpdateRouteFailureExpected()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(false);
            var res = _routeService.UpdateRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>()));
            Assert.False(res);
        }

        [Fact]
        public void UpdateBadRouteNameFailureExpected()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.UpdateRoute(new Route("name1!", "origin1", "destination1", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateBadRouteOriginFailureExpected()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.UpdateRoute(new Route("name1", "origin1!", "destination1", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateBadRouteDestinationFailureExpected()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.UpdateRoute(new Route("name1", "origin1", "destination1!", new List<Checkpoint>())));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateBadRouteCheckpointNameFailureExpected()
        {
            _routeRepo.UpdateRoute(Arg.Any<Route>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.UpdateRoute(new Route("name1", "origin1", "destination1", new List<Checkpoint>() { new Checkpoint("badNAme!") })));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void GetAllRoutesHappyPath()
        {
            var routes = new List<Route>() { new Route("name1", "origin1", "destination1", new List<Checkpoint>() { new Checkpoint("chk1") }),
                new Route("name2", "origin2", "destination2", new List<Checkpoint>() { new Checkpoint("chk2") })};

            _routeService.GetAllRoutes().Returns(routes);

            var res = _routeService.GetAllRoutes();

            Assert.Equal(routes, res);
        }





        [Fact]
        public void RemoveRouteHappyPath()
        {
            var route = new Route("name1", "origin1", "destination1", new List<Checkpoint>());
            _routeRepo.RemoveRoute(Arg.Any<long>()).Returns(route);

            var res = _routeService.RemoveRoute(1);

            Assert.Same(route, res);
        }

        [Fact]
        public void RemoveRouteNullExpected()
        {
            _routeRepo.RemoveRoute(Arg.Any<long>()).Returns((Route?)null);

            var exRes = Assert.Throws<Exception>(() => _routeService.RemoveRoute(1));
            Assert.Contains("Route doesn't exist", exRes.Message);
        }

        [Fact]
        public void RemoveRouteBadIdFailureExpected()
        {
            _routeRepo.RemoveRoute(Arg.Any<long>()).Returns((Route?)null);

            var exRes = Assert.Throws<ArgumentException>(() => _routeService.RemoveRoute(-1));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void RemoveRouteWithActiveTripFailureExpected()
        {
            _tripService.GetAllTrips().Returns(new List<TripExpandedDetailsDto>() { new TripExpandedDetailsDto(1, true, 1, "", "", 1, 1, 1, "driver1", 1, "") });

            var exRes = Assert.Throws<Exception>(() => _routeService.RemoveRoute(1));
            Assert.Contains("Route is used in active trip(s) id", exRes.Message);
        }

    }
}
