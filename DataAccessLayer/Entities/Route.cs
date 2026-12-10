using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{

    public class Route
    {
        public long Id { get; internal set; }
        public string Name { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }

        public IEnumerable<Checkpoint> Checkpoints { get; set; }

        public Route(string name, string origin, string destination, IEnumerable<Checkpoint> checkpoints)
        {
            Origin = origin;
            Destination = destination;
            Checkpoints = checkpoints;
            Name = name;
        }
    }
}
