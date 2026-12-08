namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Checkpoint
    {
        public Checkpoint(long id, string name)
        {
            Id = id;
            Name = name;
        }
        public long Id { get; }
        public string Name { get; }
        public bool IsArrived { get; set; }
    }
}
