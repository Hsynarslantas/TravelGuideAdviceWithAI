using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Entities;

namespace TravelTripProject.Controllers
{
    public class BlogController : Controller
    {
        // GET: Blog
        Context context=new Context();
        BlogComment bc = new BlogComment();
        public ActionResult Index()
        {
            // var values=context.Blogs.ToList();
            bc.Value1 = context.Blogs.ToList();
            bc.Value2 = context.Comments.OrderByDescending(x=>x.CommentId).Take(3).ToList();
            bc.Value3 = context.Blogs.OrderByDescending(x => x.BlogId).Take(3).ToList();
            return View(bc);
        }
            
        public ActionResult BlogDetail(int id)
        {
            //var findblog = context.Blogs.Where(x => x.BlogId == id).ToList();
            bc.Value1=context.Blogs.Where(X=>X.BlogId==id).ToList();
            bc.Value2 = context.Comments.OrderByDescending(x => x.CommentId).Take(3).ToList();
            bc.Value2=context.Comments.Where(x=>x.BlogId==id).ToList();
            bc.Value3 = context.Blogs.OrderByDescending(x => x.BlogId).Take(3).ToList();
            return View(bc);
        }
        [HttpGet]
        public PartialViewResult CreateComment(int id)
        {   
            ViewBag.Id = id;
            return PartialView();
        }
        [HttpPost]
        public PartialViewResult CreateComment(Comment comment)
        {
            context.Comments.Add(comment);
            context.SaveChanges();
            return PartialView();
        }
    }
}