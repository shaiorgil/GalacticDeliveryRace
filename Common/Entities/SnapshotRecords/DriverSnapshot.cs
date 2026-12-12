namespace Common.Entities.SnapshotRecords
{
    public record DriverSnapshot(long DriverId, string DriverName)
    {
        public static DriverSnapshot From(Driver driver)
        {
            return new DriverSnapshot(driver.DriverId, driver.Name);
        }
    }

}
