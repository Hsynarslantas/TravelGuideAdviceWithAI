using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Entities;

namespace TravelTripProject.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        Context context =new Context();
        public ActionResult Index()
        {
            var values = context.Blogs.ToList();
            return View(values);
        }
        public PartialViewResult Partial1()
        {
            var values=context.Blogs.ToList();
            return PartialView(values);
        }
        public PartialViewResult Partial2()
        {
            var values = context.Blogs.Take(3).ToList();
            return PartialView(values);
        }
        public PartialViewResult Partial3()
        {
            var values = context.Blogs.OrderByDescending(x=>x.BlogId).Take(3).ToList();
            return PartialView(values);
        }

    }
}