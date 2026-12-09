namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class VehicleType
    {
        public string TypeName { get; }
        public int CapacityTons{ get; }

        public VehicleType(string type, int capacity)
        {
            TypeName = type;
            CapacityTons = capacity;
        }
    }
}
