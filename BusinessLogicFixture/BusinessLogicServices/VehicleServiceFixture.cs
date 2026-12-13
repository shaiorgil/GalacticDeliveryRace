using BusinessLogic.BusinessLogicInterfaces;
using BusinessLogic.BusinessLogicServices;
using BusinessLogic.Dtos;
using Common.Entities;
using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using GalacticDeliveryRace.DataAccessLayer.RepoInterfaces;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicFixture.BusinessLogicServices
{
    public class VehicleServiceFixture
    {
        private readonly IVehicleService _vehicleService;
        private readonly IVehicleRepo _vehicleRepo = Substitute.For<IVehicleRepo>();
        private readonly ITripService _tripService = Substitute.For<ITripService>();

        public VehicleServiceFixture()
        {
            _vehicleService = new VehicleService(_vehicleRepo, _tripService);
        }


        [Fact]
        public void AddVehicleHappyPath()
        {
            _vehicleRepo.AddVehicle(Arg.Any<Vehicle>()).Returns(true);
            _vehicleRepo.GetAllVehicleTypes().Returns(new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) });
            _vehicleService.AddVehicle(1, "HoverTrack");
        }

        [Fact]
        public void AddDuplicateVehicleIdFailureExpected()
        {
            _vehicleRepo.AddVehicle(Arg.Any<Vehicle>()).Returns(false);
            _vehicleRepo.GetAllVehicleTypes().Returns(new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) });

            var exRes = Assert.Throws<Exception>(() => _vehicleService.AddVehicle(1, "HoverTrack"));
            Assert.Contains("already exists", exRes.Message);
        }

        [Fact]
        public void AddVehicleBadIdFailureExpected()
        {
            _vehicleRepo.AddVehicle(Arg.Any<Vehicle>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _vehicleService.AddVehicle(-1, "HoverTrack"));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void AddBadVehicleTypeFailureExpected()
        {
            _vehicleRepo.AddVehicle(Arg.Any<Vehicle>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _vehicleService.AddVehicle(1, "typo"));
            Assert.Contains("Unsupported Vehicle Type", exRes.Message);
        }

        [Fact]
        public void UpdateVehicleTypeHappyPath()
        {
            var vehicle = new Vehicle(1, new VehicleType("RocketVan", 200));
            _vehicleRepo.GetAllVehicleTypes().Returns(new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) });
            _vehicleRepo.UpdateVehicle(Arg.Any<Vehicle>()).Returns(true);

            Assert.True(_vehicleService.UpdateVehicle(1, "SpaceCycle"));
            _vehicleRepo.Received(1).UpdateVehicle(Arg.Is<Vehicle>(v => v.VehicleId == 1 && v.Type.TypeName == "SpaceCycle" && v.Type.CapacityTons == 50));
        }

        [Fact]
        public void UpdateVehicleTypeFailureExpected()
        {
            _vehicleRepo.UpdateVehicle(Arg.Any<Vehicle>()).Returns(false);
            _vehicleRepo.GetAllVehicleTypes().Returns(new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("RocketVan", 200), new VehicleType("SpaceCycle", 50) });

            Assert.False(_vehicleService.UpdateVehicle(1, "HoverTrack"));
        }

        [Fact]
        public void UpdateBadTypeFailureExpected()
        {
            _vehicleRepo.UpdateVehicle(Arg.Any<Vehicle>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _vehicleService.UpdateVehicle(1, "shai"));
            Assert.Contains("Unsupported Vehicle Type", exRes.Message);
        }

        [Fact]
        public void UpdateBadIdFailureExpected()
        {
            _vehicleRepo.UpdateVehicle(Arg.Any<Vehicle>()).Returns(true);

            var exRes = Assert.Throws<ArgumentException>(() => _vehicleService.UpdateVehicle(-1, "HoverTrack"));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void RemoveVehicleHappyPath()
        {
            var vehicle = new Vehicle(1, new VehicleType("RocketVan", 200));
            _vehicleRepo.RemoveVehicle(Arg.Any<long>()).Returns(vehicle);

            var res = _vehicleService.RemoveVehicle(1);

            Assert.True(res);
        }

        [Fact]
        public void RemoveVehicleNullExpected()
        {
            _vehicleRepo.RemoveVehicle(Arg.Any<long>()).Returns((Vehicle?)null);

            var exRes = Assert.Throws<Exception>(() => _vehicleService.RemoveVehicle(1));
            Assert.Contains("Vehicle doesn't exist", exRes.Message);
        }

        [Fact]
        public void RemoveBadIdFailureExpected()
        {
            var vehicle = new Vehicle(1, new VehicleType("RocketVan", 200));
            _vehicleRepo.RemoveVehicle(Arg.Any<long>()).Returns(vehicle);

            var exRes = Assert.Throws<ArgumentException>(() => _vehicleService.RemoveVehicle(-1));
            Assert.Contains("not valid", exRes.Message);
        }

        [Fact]
        public void RemoveVehicleWithActiveTripFailureExpected()
        {
            _tripService.GetAllTrips().Returns(new List<TripExpandedDetailsDto>() { new TripExpandedDetailsDto(1, true, 1, "", "", 1, 1, 1, "driver1", 2, "") });

            var exRes = Assert.Throws<Exception>(() => _vehicleService.RemoveVehicle(2));
            Assert.Contains("Vehicle in active trip(s) id", exRes.Message);
        }

        [Fact]
        public void GetAllVehiclesHappyPath()
        {
            var vehicles = new List<Vehicle>() { new Vehicle(1, new VehicleType("HoverTrack", 500)), new Vehicle(2, new VehicleType("HoverTrack", 200)), new Vehicle(3, new VehicleType("HoverTrack", 50)) };

            _vehicleRepo.GetAllVehicles().Returns(vehicles);

            var res = _vehicleService.GetAllVehicles();

            Assert.Equal(vehicles, res);
        }

        [Fact]
        public void GetAllVehicleTypesHappyPath()
        {
            var vehicleTypes = new List<VehicleType>() { new VehicleType("HoverTrack", 500), new VehicleType("HoverTrack", 200) };

            _vehicleRepo.GetAllVehicleTypes().Returns(vehicleTypes);

            var res = _vehicleService.GetAllVehicleTypes();

            Assert.Equal(vehicleTypes, res);
        }
    }
}
