using Keroles_Ayman_Sharmokh.Data;
using Keroles_Ayman_Sharmokh.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keroles_Ayman_Sharmokh.Controllers
{
    public class TasksController : Controller
    {
        private readonly App_DbContext _db;
        public TasksController(App_DbContext db)
        {
            _db = db;
        }
        public IActionResult TableOfTasks()
        {
            var data = _db.Tasks.ToList();
            return View(data);
        }

        public IActionResult AddOfTasks()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddOfTasks(Taask t)
        {
            if (ModelState.IsValid)
            {
                _db.Tasks.Add(t);
                _db.SaveChanges();
                return RedirectToAction("TableOfTasks");

            }
            else { 
            return View();
            }
           
        }
        public IActionResult UpdateOfTasks(int? id)
        {
            var data = _db.Tasks.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult UpdateOfTasks(Taask t)
        {
     
                _db.Tasks.Update(t);
                _db.SaveChanges();
                return RedirectToAction("TableOfTasks");
        }

        public IActionResult DeleteOfTasks(int? id)
        {
            var data = _db.Tasks.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult DeleteOfTasks(Taask t)
        {

            _db.Tasks.Remove(t);
            _db.SaveChanges();
            return RedirectToAction("TableOfTasks");
        }
    }
}
