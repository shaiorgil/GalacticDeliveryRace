namespace BusinessLogic.Dtos
{
    public record TripExpandedDetailsDto(long TripId, bool IsActive, long routeId, string Origin, string Destination, int CurrentProgress, int CheckpointsAmount, long DriverId, string DriverName, long VehicleId, string VehicleType);
}
