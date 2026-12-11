using System.Collections.Concurrent;

namespace Common.Entities
{
    public class Trip
    {
        public long TripId { get; set; }
        public long RouteId { get; set; }
        public long DriverId { get; set; }
        public long VehicleId { get; set; }
        public bool IsActive { get; set; } = true;
        public ConcurrentQueue<TripEvent> TripEvents { get;  } = new ConcurrentQueue<TripEvent>();

        public Trip(long routeId, long driverId, long vehicleId)
        {
            RouteId = routeId;
            DriverId = driverId;
            VehicleId = vehicleId;
        }
    }
}
