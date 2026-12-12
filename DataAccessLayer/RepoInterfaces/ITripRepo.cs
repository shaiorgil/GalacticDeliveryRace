using Common.Entities;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface ITripRepo
    {
        bool AddTrip(Trip trip);
        Trip? RemoveTrip(long id);
        IEnumerable<Trip> GetAllTrips();
        Trip? GetTripInfoById(long id);
        bool AddTripEvent(long tripId, TripEvent e);
        void MarkNotActive(long tripId);

    }
}
