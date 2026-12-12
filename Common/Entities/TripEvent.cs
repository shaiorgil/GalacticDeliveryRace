namespace Common.Entities
{
    public class TripEvent
    {
        public long Id{ get; set; }
        public GalacticEventsEnum TripEventType { get; }
        public string Details { get; set; }
        public DateTime UTCTime { get; set; }
        public TripEvent(string details, DateTime time, GalacticEventsEnum eventType)
        {
            TripEventType = eventType;
            Details = details;
            UTCTime = time;
        }
    }
}
