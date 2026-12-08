using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{

    public class Route
    {
        public string Origin { get; }
        public string Destination { get; }

        public readonly List<Checkpoint> Checkpoints = new List<Checkpoint>();

        public Route(string origin, string destination, List<Checkpoint> checkpoints)
        {
            Origin = origin;
            Destination = destination;
            Checkpoints = checkpoints;
        }
    }
}
