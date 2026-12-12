using BusinessLogic.Dtos;
using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripService
    {
        bool StartATrip(Route route, Driver driver, Vehicle vehicle);
        Trip? RemoveTrip(long id);
        bool CancelTrip(long id);
        IEnumerable<TripExpandedDetailsDto> GetAllTrips();
        bool AddTripEvent(long tripId, string description, DateTime timeUtc, GalacticEventsEnum ge);
        TripSummarysDto? GetTripSummary(long id);
    }
}
