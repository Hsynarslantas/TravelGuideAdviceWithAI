using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class MultiRestaurant
    {
        public ICollection<Restaurant> Value1 { get; set; }
        public ICollection<Restaurant> Value2 { get; set; }
        public ICollection<Restaurant> Value3 { get; set; }
    }
}