using BusinessLogic.Dtos;
using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface ITripService
    {
        bool StartATrip(Trip trip);
        Trip? Remove(long id);
        bool CancelTrip(long id);
        IEnumerable<TripExpandedDetailsDto> GetAllTrips();
        bool AddTripEvent(long tripId, TripEvent e);
    }
}
