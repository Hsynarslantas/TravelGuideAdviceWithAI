using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;

using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Entities;

namespace TravelTripProject.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        // GET: Admin
        Context context=new Context();
        public ActionResult Index()
        {
            var values=context.Blogs.ToList();
            return View(values);
        }
        [HttpGet]
        public ActionResult CreateBlog()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult CreateBlog(Blog blog)
        {
            var values = context.Blogs.Add(blog);
            return View(values);
        }
      
        public ActionResult GetBlog(int id)
        {
            var values=context.Blogs.Find(id);
            return View("GetBlog",values);
        }
        public ActionResult UpdateBlog(Blog blog)
        {
            var values = context.Blogs.Find(blog.BlogId);
            values.Description= blog.Description;
            values.Title= blog.Title;
            values.BlogImageUrl= blog.BlogImageUrl;
            values.Date=blog.Date;
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult RemoveBlog(int id)
        {

            var values = context.Blogs.Find(id);
            context.Blogs.Remove(values);
            return RedirectToAction("Index");
        }
        public ActionResult CommentList()
        {
            var values=context.Comments.ToList();
            return View(values);
        }
        public ActionResult RemoveComment(int id)
        {
            var values = context.Comments.Find(id);
            context.Comments.Remove(values);
            return RedirectToAction("Index");
        }
        public ActionResult GetComment(int id)
        {
            var values = context.Blogs.Find(id);
            return View("GetComment", values);
        }
        public ActionResult UpdateComment(Comment comment)
        {
            var values = context.Comments.Find(comment.CommentId);
            values.Username = comment.Username;
            values.Mail = comment.Mail;
            values.Message = comment.Message;
            
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult ContactList()
        {
            var values=context.Contacts.ToList();
            return View(values);
        }
        [HttpGet]
        public ActionResult GetContact(int id)
        {
            var values=context.Contacts.Find(id);
            return View("GetContact",values);
        }
        [HttpPost]
        public ActionResult UpdateContact(Contact contact)
        {
            var values=context.Contacts.Find(contact.ContactId);
            values.NameSurname = contact.NameSurname;
            values.Mail=contact.Mail;
            values.Subject = contact.Subject;
            context.SaveChanges();
            return RedirectToAction("ContactList");
        }
        public ActionResult RemoveContact()
        {

            return View();
        }


    }
}