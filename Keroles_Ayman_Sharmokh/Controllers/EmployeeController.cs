using Keroles_Ayman_Sharmokh.Data;
using Keroles_Ayman_Sharmokh.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keroles_Ayman_Sharmokh.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly App_DbContext _db;
        public EmployeeController(App_DbContext db)
        {
            _db = db;
        }
        public IActionResult TableOfEmployee()
        {
            var data = _db.Employees.ToList();
            return View(data);
        }

        public IActionResult AddOfEmployee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddOfEmployee(Employee t)
        {
            if (ModelState.IsValid)
            {
                _db.Employees.Add(t);
                _db.SaveChanges();
                return RedirectToAction("TableOfEmployee");

            }
            else
            {
                return View();
            }

        }
        public IActionResult UpdateOfEmployee(int? id)
        {
            var data = _db.Employees.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult UpdateOfEmployee(Employee t)
        {

            _db.Employees.Update(t);
            _db.SaveChanges();
            return RedirectToAction("TableOfEmployee");
        }

        public IActionResult DeleteOfEmployees(int? id)
        {
            var data = _db.Employees.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult DeleteOfEmployees(Employee t)
        {

            _db.Employees.Remove(t);
            _db.SaveChanges();
            return RedirectToAction("TableOfEmployee");
        }

        public IActionResult ViewOfTasks(int? id)
        {

            var data = _db.Tasks.Where(e => e.Employee_Id == id);
            return View(data);
        }

    }
}
