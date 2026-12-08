using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public enum PossibleEvents
    {
        RouteStarted,
        RouteCompleted,
        CheckpointReached,
        Unexpected
    }
    public class TripEvent
    {
        public PossibleEvents TripEventType;
        public string? Details { get; set; }
        public DateTime UTCTime { get; set; }
    }
}
