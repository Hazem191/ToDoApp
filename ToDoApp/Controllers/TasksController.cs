using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Data;
using ToDoApp.Model;

namespace ToDoApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly ToDoDbContext _context;
        public TasksController(ToDoDbContext context)
        {
            _context = context;
        }
        //Display list of tasks with filtering and searching
        public async Task<IActionResult> Index(string? filter, string? searchString)
        {
            var tasks = _context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(filter))
            {
                tasks = filter switch
                {
                    "completed" => tasks.Where(t => t.IsCompleted),
                    "pending" => tasks.Where(t => !t.IsCompleted),
                    _ => tasks
                };
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                tasks = tasks.Where(t => t.Title.Contains(searchString) ||
                                         (t.Description != null && t.Description.Contains(searchString)));
            }

            ViewBag.CurrentFilter = filter;
            ViewBag.SearchString = searchString;

            return View(await tasks.OrderByDescending(t => t.DueDate).ToListAsync());
        }
        //Display details of a specific task
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            return View(task);
        }
        //Add new task
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,DueDate,Priority")] TaskItem task)
        {
            if (ModelState.IsValid)
            {
                task.CreatedAt = DateTime.Now;
                task.IsCompleted = false;
                _context.Add(task);
                await _context.SaveChangesAsync();
                TempData["Success"] = "The task has been successfully added! ✅";
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        //Edit existing task
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DueDate,Priority,IsCompleted,CreatedAt")] TaskItem task)
        {
            if (id != task.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(task);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "The task has been successfully modified! ✏️";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskExists(task.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }
        // Switching the achievement status (Ajax or Form)
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            task.IsCompleted = !task.IsCompleted;
            _context.Update(task);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, isCompleted = task.IsCompleted });
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? Url.Action("Index"));
        }
        //Delete existing task
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var task = await _context.Tasks.FirstOrDefaultAsync(m => m.Id == id);
            if (task == null)
                return NotFound();

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                TempData["Success"] = "The task has been successfully deleted! 🗑️";
            }

            return RedirectToAction(nameof(Index));
        }
        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
    }
}
