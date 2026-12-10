namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Trip
    {
        public long TripId { get; internal set; }
       // public string Name { get; set; }
       // public DateTime StartTimeUtc { get; set; }
      //  public DateTime EndTimeUtc{ get; set; }
        public long RouteId { get; set; }
        public long DriverId { get; set; }
        public long VehicleId { get; set; }
        public List<TripEvent> TripEvents { get;  } = new List<TripEvent>();

        public Trip(long routeId, long driverId, long vehicleId)
        {
            //  Name = name;
            RouteId = routeId;
            DriverId = driverId;
            VehicleId = vehicleId;
        }
    }
}
