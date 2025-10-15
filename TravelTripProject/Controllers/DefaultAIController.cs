using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Services;

namespace TravelTripProject.Controllers
{
    public class DefaultAIController : Controller
    {
        private readonly ChatGptService _chatService = new ChatGptService();
        // GET: DefaultAI
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Ask(string message)
        {
            var reply = await _chatService.GetChatReplyAsync(message);
            ViewBag.BotReply = reply;
            ViewBag.UserMessage = message;
            return View("Index");
        }
    }
}