namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Checkpoint
    {
        //won't be used in this assignment - just preparation for future use
        private readonly long xLocation;
        private readonly long yLocation;
        private readonly long starSystemLocation;

        public Checkpoint(string name)
        {
            Name = name;
        }
        public long Id { get; set; }
        public string Name { get; }
        public bool IsArrived { get; set; }
        public DateTime ArrivedAtUtc { get; set; }
    }
}
