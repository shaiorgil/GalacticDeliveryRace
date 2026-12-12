using Common.Entities;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IDriverRepo
    {
        bool AddDriver(Driver driver);
        bool Update(long id, string name);
        Driver? Remove(long id);
        IEnumerable<Driver> GetAllDrivers();
        Driver? GetDriverById(long id);

    }
}
