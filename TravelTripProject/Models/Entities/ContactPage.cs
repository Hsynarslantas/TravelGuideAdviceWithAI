using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class ContactPage
    {
        public ICollection<Contact> Value1 { get; set; }
        public ICollection<Address> Value2 { get; set; }
    }
}