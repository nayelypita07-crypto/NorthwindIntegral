using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;
using NorthwindIntegral.Helpers;

namespace NorthwindIntegral.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly NorthwindContext _context;

        public EmployeesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index(int page = 1)
        {
            var query = _context.Employees
                .Include(e => e.ReportsToNavigation)
                .OrderBy(e => e.EmployeeId);
            return View(await PaginatedList<Employee>.CreateAsync(query, page));
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["ReportsTo"] = new SelectList(_context.Employees, "EmployeeId", "LastName");
            return View();
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(employee);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Empleado creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar. Comprueba que los datos no superan los límites de la base de datos.");
                }
            }
            ViewData["ReportsTo"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employee.ReportsTo);
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewData["ReportsTo"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employee.ReportsTo);
            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["ReportsTo"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employee.ReportsTo);
                return View(employee);
            }

            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return NotFound();

            existing.LastName = employee.LastName;
            existing.FirstName = employee.FirstName;
            existing.Title = employee.Title;
            existing.TitleOfCourtesy = employee.TitleOfCourtesy;
            existing.BirthDate = employee.BirthDate;
            existing.HireDate = employee.HireDate;
            existing.Address = employee.Address;
            existing.City = employee.City;
            existing.Region = employee.Region;
            existing.PostalCode = employee.PostalCode;
            existing.Country = employee.Country;
            existing.HomePhone = employee.HomePhone;
            existing.Extension = employee.Extension;
            existing.Notes = employee.Notes;
            existing.ReportsTo = employee.ReportsTo;
            existing.PhotoPath = employee.PhotoPath;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Empleado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo guardar. Comprueba que los datos no superan los límites de la base de datos.");
                ViewData["ReportsTo"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employee.ReportsTo);
                return View(employee);
            }
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction(nameof(Index));

            try
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Empleado eliminado correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar: el empleado tiene pedidos o territorios relacionados.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(short id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id);
        }
    }
}
