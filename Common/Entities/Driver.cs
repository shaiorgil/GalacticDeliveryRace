namespace Common.Entities
{
    public class Driver
    {
        public Driver(long id, string name)
        {
            DriverId = id;
            Name = name;
        }

        public long DriverId { get; }
        public string Name { get; set; }
    }
}
