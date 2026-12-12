namespace BusinessLogic.Dtos
{
    public record TripExpandedDetailsDto(long TripId, bool IsActive, string Origin, string Destination, int CompletedProgress, int checkpointsAmount, string DriverName, long VehicleId, string VehicleType);
}
