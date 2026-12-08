using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Driver
    {
        public Driver(long id, string name)
        {
            DriverId = id;
            Name = name;
        }

        // assumption - ID shouldn't change
        public long DriverId { get; }
        public string Name { get; set; }
    }
}
