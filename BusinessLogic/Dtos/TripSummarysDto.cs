using Common.Entities;

namespace BusinessLogic.Dtos
{
    public record TripSummarysDto(long TripId, string Origin, string Destination, IReadOnlyList<Checkpoint> CheckpointsVisited, IReadOnlyList<TripEvent> Events, long DriverId, string DriverName, long VehicleId, string VehicleType, int VehicleCapacity);

}
