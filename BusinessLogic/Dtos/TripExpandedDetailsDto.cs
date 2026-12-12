using Common.Entities;

namespace BusinessLogic.Dtos
{
    public record TripExpandedDetailsDto(long TripId, bool IsActive, string Origin, string Destination, int CurrentProgress, int CheckpointsAmount, string DriverName, long VehicleId, string VehicleType);
    //public record TripSummarysDto(string Origin, string Destination, List<Checkpoint> CheckpointsVisited,  int DriverId, string DriverName, long VehicleId, string VehicleType, int vehicleCapacity);

}
