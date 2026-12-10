using GalacticDeliveryRace.DataAccessLayer.InMemoryRepo;
using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class TripEvent
    {
        public long Id{ get; set; }
        public GalacticEvents TripEventType;
        public string Details { get; set; }
        public DateTime UTCTime { get; set; }
        public TripEvent(string details, DateTime time, GalacticEvents eventType)
        {
            TripEventType = eventType;
            Details = details;
            UTCTime = time;
        }
    }
}
