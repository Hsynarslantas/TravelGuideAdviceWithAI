using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class MultiDestination
    {
        public ICollection<SummerVocation> Value1 { get; set; }
        public ICollection<Hotel> Value2 { get; set; }
        public ICollection<Hotel> Value3 { get; set; }
    }
}