using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{

    public class Route
    {
        public long Id { get; internal set; }
        public string Name { get; }
        public string Origin { get; }
        public string Destination { get; }

        public IReadOnlyList<Checkpoint> Checkpoints { get; }

        public Route(string name, string origin, string destination, IReadOnlyList<Checkpoint> checkpoints)
        {
            Origin = origin;
            Destination = destination;
            Checkpoints = checkpoints;
            Name = name;
        }
    }
}
