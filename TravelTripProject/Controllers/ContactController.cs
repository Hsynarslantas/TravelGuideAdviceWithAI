using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Entities;

namespace TravelTripProject.Controllers
{
    public class ContactController : Controller
    {
        // GET: Contact
        Context context=new Context();
        ContactPage cp=new ContactPage();
        public ActionResult Index()
        {
            cp.Value2=context.Addresses.ToList();
            return View(cp);
        }
        [HttpGet]
        public PartialViewResult CreateContact()
        {
            return PartialView();
        }
        [HttpPost]
        public PartialViewResult CreateContact(Contact contact)
        {
            context.Contacts.Add(contact);
            context.SaveChanges();
            return PartialView();
        }
    }
}