using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // GET: Upsert (id = 0 => Create, id > 0 => Edit)
        public IActionResult Upsert(int id = 0)
        {
            if (id == 0)
            {
                // Create mode - blank form
                return View(new Employee());
            }
            else
            {
                // Edit mode - load existing record
                var employee = _context.Employees.Find(id);
                if (employee == null)
                {
                    return NotFound();
                }
                return View(employee);
            }
        }

        // POST: Upsert (handles both Insert and Update)
        [HttpPost]
        public IActionResult Upsert(Employee employee)
        {
            if (ModelState.IsValid)
            {
                if (employee.Id == 0)
                {
                    // Insert
                    _context.Employees.Add(employee);
                }
                else
                {
                    // Update
                    _context.Employees.Update(employee);
                }

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // GET: Delete confirmation page
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        // POST: Actual delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}