using System;
using System.Collections.Generic;
using System.Text;

namespace GalacticDeliveryRace.DataAccessLayer.Entities
{
    public class Driver
    {
        public Driver(string name, long _id)
        {
            Name = name;
            DriverId = _id;
        }

        // assumption - ID shouldn't change
        public long DriverId { get; }
        public string Name { get; set; }
    }
}
