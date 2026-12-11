using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IDriverService
    {
        bool Add(Driver driver);
        bool Update(Driver driver);
        Driver? Remove(long id);
        IEnumerable<Driver> GetAllDrivers();
    }
}
