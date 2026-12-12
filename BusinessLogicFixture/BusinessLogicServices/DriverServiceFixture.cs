using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.BusinessLogicServices;
using BusinessLogic.Dtos;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using NSubstitute;

namespace BusinessLogicFixture.BusinessLogicServices
{
    public class DriverServiceFixture
    {
        private readonly DriverService _driverService;
        private readonly IDriverRepo _driverRepo = Substitute.For<IDriverRepo>();
        private readonly ITripService _tripService = Substitute.For<ITripService>();
        public DriverServiceFixture()
        {
            _driverService = new DriverService(_driverRepo, _tripService);
        }

        [Fact]
        public void AddDriverHappyPath()
        {
            _driverRepo.AddDriver(Arg.Any<Driver>()).Returns(true);

            _driverService.Add(1, "Shai");
        }

        [Fact]
        public void AddDuplicateDriverIdFailureExpected()
        {
            _driverRepo.AddDriver(Arg.Any<Driver>()).Returns(false);

            var exRes = Assert.Throws<Exception>(() => _driverService.Add(1, "shai"));
            Assert.Contains("already exists", exRes.Message);
        }

        [Fact]
        public void AddBadIdFailureExpected()
        {
            _driverRepo.AddDriver(Arg.Any<Driver>()).Returns(false);

            var exRes = Assert.Throws<ArgumentException>(() => _driverService.Add(-1, "shai"));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void AddBadCharFailureExpected()
        {
            _driverRepo.AddDriver(Arg.Any<Driver>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _driverService.Add(1, "shai!"));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateDriverNameHappyPath()
        {
            _driverRepo.Update(Arg.Any<long>(), Arg.Any<string>()).Returns(true);

            Assert.True(_driverService.Update(1, "Shai"));
            _driverRepo.Received(1).Update(1, "Shai");
        }

        [Fact]
        public void UpdateDriverNameFailureExpected()
        {
            _driverRepo.Update(Arg.Any<long>(), Arg.Any<string>()).Returns(false);

            Assert.False(_driverService.Update(1, "Shai"));
        }

        [Fact]
        public void UpdateBadCharsFailureExpected()
        {
            _driverRepo.Update(Arg.Any<long>(), Arg.Any<string>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _driverService.Update(1, "shai!"));
            Assert.Contains("has special characters", exRes.Message);
        }

        [Fact]
        public void UpdateBadIdFailureExpected()
        {
            _driverRepo.Update(Arg.Any<long>(), Arg.Any<string>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _driverService.Update(-1, "shai"));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void RemoveDriverHappyPath()
        {
            var driver = new Driver(1, "Shai");
            _driverRepo.Remove(Arg.Any<long>()).Returns(driver);

            var res = _driverService.Remove(1);

            Assert.Same(driver, res);
        }

        [Fact]
        public void RemoveDriverNullExpected()
        {
            _driverRepo.Remove(Arg.Any<long>()).Returns((Driver?)null);

            var exRes = Assert.Throws<Exception>(() => _driverService.Remove(1));
            Assert.Contains("Driver doesn't exist", exRes.Message);
        }

        [Fact]
        public void RemoveBadIdFailureExpected()
        {
            _driverRepo.Remove(Arg.Any<long>()).Returns((Driver?)null);

            var exRes = Assert.Throws<ArgumentException>(() => _driverService.Remove(-1));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void RemoveDriverWithActiveTripFailureExpected()
        {
          //  var driver = new Driver(2, "drv");
          //  _driverRepo.Remove(Arg.Any<long>()).Returns(driver);
            _tripService.GetAllTrips().Returns(new List<TripExpandedDetailsDto>() { new TripExpandedDetailsDto(1, true, "", "", 1, 1, 1, "driver1", 1, "")});

            var exRes = Assert.Throws<Exception>(() => _driverService.Remove(1));
            Assert.Contains("Driver in active trip id", exRes.Message);
        }

        [Fact]
        public void GetAllDriversHappyPath()
        {
            var drivers = new List<Driver>() { new Driver(1, "driver1"), new Driver(2, "driver2") , new Driver(3, "driver2") };

            _driverRepo.GetAllDrivers().Returns(drivers);

            var res = _driverService.GetAllDrivers();

            Assert.Equal(drivers, res);
        }
    }
}
