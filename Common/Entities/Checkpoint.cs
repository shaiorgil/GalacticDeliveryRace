namespace Common.Entities
{
    public class Checkpoint
    {
        public Checkpoint(string name)
        {
            Name = name;
        }
        public long Id { get; set; }
        public string Name { get; }
    }
}
