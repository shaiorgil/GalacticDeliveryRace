using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Entities.SnapshotRecords
{
    public record RouteSnapshot(long RouteId, string Name, string Origin, string Destination, IReadOnlyList<Checkpoint> Checkpoints)
    {
        public static RouteSnapshot From(Route route)
        {
            return new RouteSnapshot (route.Id, route.Name, route.Origin, route.Destination, route.Checkpoints.Select(x => new Checkpoint(x.Name)).ToList());
        }
    }

}
