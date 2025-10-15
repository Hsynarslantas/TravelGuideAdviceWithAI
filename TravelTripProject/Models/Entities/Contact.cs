using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TravelTripProject.Models.Entities
{
    public class Contact
    {
        [Key]
        public int ContactId { get; set; }
        public string NameSurname { get; set; }
        public string Mail  { get; set; }
        public string Subject  { get; set; }

    }
}