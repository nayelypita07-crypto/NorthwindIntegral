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
    public class EmployeeTerritoriesController : Controller
    {
        private readonly NorthwindContext _context;

        public EmployeeTerritoriesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: EmployeeTerritories
        public async Task<IActionResult> Index(int page = 1)
        {
            var query = _context.EmployeeTerritories
                .Include(e => e.Employee)
                .Include(e => e.Territory)
                .OrderBy(e => e.EmployeeId).ThenBy(e => e.TerritoryId);
            return View(await PaginatedList<EmployeeTerritory>.CreateAsync(query, page));
        }

        // GET: EmployeeTerritories/Details/5/T01
        public async Task<IActionResult> Details(short employeeId, string territoryId)
        {
            var employeeTerritory = await _context.EmployeeTerritories
                .Include(e => e.Employee)
                .Include(e => e.Territory)
                .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
            if (employeeTerritory == null) return NotFound();

            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "LastName");
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryDescription");
            return View();
        }

        // POST: EmployeeTerritories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(employeeTerritory);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Asignación empleado-territorio creada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty,
                        "Ese empleado ya tiene asignado ese territorio.");
                }
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryDescription", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Edit/5/T01
        public async Task<IActionResult> Edit(short employeeId, string territoryId)
        {
            var employeeTerritory = await _context.EmployeeTerritories.FindAsync(employeeId, territoryId);
            if (employeeTerritory == null) return NotFound();

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryDescription", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // POST: EmployeeTerritories/Edit/5/T01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short employeeId, string territoryId, [Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            if (employeeId != employeeTerritory.EmployeeId || territoryId != employeeTerritory.TerritoryId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employeeTerritory);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Asignación actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeTerritoryExists(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "LastName", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryDescription", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Delete/5/T01
        public async Task<IActionResult> Delete(short employeeId, string territoryId)
        {
            var employeeTerritory = await _context.EmployeeTerritories
                .Include(e => e.Employee)
                .Include(e => e.Territory)
                .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
            if (employeeTerritory == null) return NotFound();

            return View(employeeTerritory);
        }

        // POST: EmployeeTerritories/Delete/5/T01
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short employeeId, string territoryId)
        {
            var employeeTerritory = await _context.EmployeeTerritories.FindAsync(employeeId, territoryId);
            if (employeeTerritory == null) return RedirectToAction(nameof(Index));

            try
            {
                _context.EmployeeTerritories.Remove(employeeTerritory);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Asignación eliminada correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar: existen registros relacionados.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeTerritoryExists(short employeeId, string territoryId)
        {
            return _context.EmployeeTerritories.Any(e => e.EmployeeId == employeeId && e.TerritoryId == territoryId);
        }
    }
}
