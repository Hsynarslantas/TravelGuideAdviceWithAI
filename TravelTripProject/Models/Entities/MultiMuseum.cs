using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class MultiMuseum
    {
        public ICollection<Museum> Value1 { get; set; }
        public ICollection<Museum> Value2 { get; set; }
        public ICollection<Museum> Value3 { get; set; }
    }
}