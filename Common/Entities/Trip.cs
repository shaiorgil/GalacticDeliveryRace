using Common.Entities.SnapshotRecords;
using System.Collections.Concurrent;

namespace Common.Entities
{

    public class Trip
    {
        public long TripId { get; set; }
        public RouteSnapshot RouteRec { get; }
        public DriverSnapshot DriverRec { get; }
        public VehicleSnapshot VehicleRec { get; }
        public bool IsActive { get; set; } = true;
        public ConcurrentQueue<TripEvent> TripEvents { get; } = new ConcurrentQueue<TripEvent>();

        public Trip(RouteSnapshot route, DriverSnapshot driver, VehicleSnapshot vehicle)
        {
            RouteRec = route;
            DriverRec = driver;
            VehicleRec = vehicle;
        }
    }
}
