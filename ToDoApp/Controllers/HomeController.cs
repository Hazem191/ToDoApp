using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoApp.Models;

namespace ToDoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ToDoApp.Data.ToDoDbContext _context;

        public HomeController(ToDoApp.Data.ToDoDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var totalTasks = _context.Tasks.Count();
            var completedTasks = _context.Tasks.Count(t => t.IsCompleted);
            var pendingTasks = totalTasks - completedTasks;

            ViewBag.TotalTasks = totalTasks;
            ViewBag.CompletedTasks = completedTasks;
            ViewBag.PendingTasks = pendingTasks;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
