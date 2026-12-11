using System.Collections.Concurrent;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Trip
    {
        public long TripId { get; internal set; }
       // public string Name { get; set; }
       // public DateTime StartTimeUtc { get; set; }
      //  public DateTime EndTimeUtc{ get; set; }
        public long RouteId { get; internal set; }
        public long DriverId { get; internal set; }
        public long VehicleId { get; internal set; }
        internal ConcurrentQueue<TripEvent> TripEvents { get;  } = new ConcurrentQueue<TripEvent>();

        public Trip(long routeId, long driverId, long vehicleId)
        {
            //  Name = name;
            RouteId = routeId;
            DriverId = driverId;
            VehicleId = vehicleId;
        }
    }
}
