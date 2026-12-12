namespace Common.Entities.SnapshotRecords
{
    public record VehicleSnapshot(long VehicleId, string VehicleTypeNAme, int CapacityTons)
    {
        public static VehicleSnapshot From(Vehicle vehicle)
        {
            return new VehicleSnapshot(vehicle.VehicleId, vehicle.Type.TypeName, vehicle.Type.CapacityTons);
        }
    }

}
