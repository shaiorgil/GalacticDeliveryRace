using Common.Entities;

namespace BusinessLogic.BusinessLogicInterfaces
{
    public interface IDriverService
    {
        void Add(long id, string name);
        bool Update(long id, string name);
        Driver? Remove(long id);
        IEnumerable<Driver> GetAllDrivers();
    }
}
