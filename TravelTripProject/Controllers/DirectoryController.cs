using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Entities;

namespace TravelTripProject.Controllers
{
    public class DirectoryController : Controller
    {
        // GET: Directory
        Context context=new Context();
        MultiDestination md= new MultiDestination();
        MultiMuseum mm=new MultiMuseum();
        MultiRestaurant mr = new MultiRestaurant();
        public ActionResult Index()
        {
            md.Value1=context.SummerVocations.ToList();
            md.Value2=context.Hotels.Take(13).ToList();
            md.Value3=context.Hotels.OrderByDescending(x=>x.HotelId).Take(13).ToList();
            return View(md);
        }
        public ActionResult Restaurant()
        {
            mr.Value1 = context.Restaurants.Take(5).ToList();
            mr.Value2 = context.Restaurants.Take(8).ToList();
            mr.Value3 = context.Restaurants.OrderByDescending(x => x.RestaurantId).Take(8).ToList();
            return View(mr);
        }
        public ActionResult Museum()
        {
            mm.Value1 = context.Museums.Take(5).ToList();
            mm.Value2 = context.Museums.Take(8).ToList();
            mm.Value3 = context.Museums.OrderByDescending(x => x.MuseumId).Take(8).ToList();
            return View(mm);
        }
    }
}