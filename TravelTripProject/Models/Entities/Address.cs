using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class Address
    {
        [Key]
        public int AddressId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AddressOpen { get; set; }
        public string PhoneNumber { get; set; }
        public string Location  { get; set; }
    }
}