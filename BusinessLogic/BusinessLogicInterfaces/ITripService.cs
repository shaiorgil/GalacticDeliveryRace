using BusinessLogic.Dtos;
using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripService
    {
        bool StartATrip(long routeId, long driverId, long vehicleId);
        Trip? RemoveTrip(long id);
        bool CancelTrip(long id);
        IEnumerable<TripExpandedDetailsDto> GetAllTrips();
        bool AddTripEvent(long tripId, string description, DateTime timeUtc, GalacticEventsEnum ge);
    }
}
