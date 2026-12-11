using Common.Entities;

namespace GalacticDeliveryRace.DataAccessLayer.RepoInterfaces
{
    public interface IDriverRepo
    {
         bool Add(Driver driver);
         bool Update(Driver driver);
         Driver? Remove(long id);
        IEnumerable<Driver> GetAllDrivers();
        Driver? GetDriverById(long id);
    }
}
