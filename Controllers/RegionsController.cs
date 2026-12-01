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
    public class RegionsController : Controller
    {
        private readonly NorthwindContext _context;

        public RegionsController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Regions
        public async Task<IActionResult> Index(int page = 1)
        {
            var query = _context.Regions.OrderBy(r => r.RegionId);
            return View(await PaginatedList<Region>.CreateAsync(query, page));
        }

        // GET: Regions/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null) return NotFound();

            var region = await _context.Regions
                .FirstOrDefaultAsync(m => m.RegionId == id);
            if (region == null) return NotFound();

            return View(region);
        }

        // GET: Regions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Regions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegionDescription")] Region region)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(region);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Región creada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar. Comprueba que los datos no superan los límites de la base de datos.");
                }
            }
            return View(region);
        }

        // GET: Regions/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();

            var region = await _context.Regions.FindAsync(id);
            if (region == null) return NotFound();

            return View(region);
        }

        // POST: Regions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("RegionId,RegionDescription")] Region region)
        {
            if (id != region.RegionId) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(region);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Región actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegionExists(region.RegionId)) return NotFound();
                    else throw;
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar. Comprueba que los datos no superan los límites de la base de datos.");
                    return View(region);
                }
                return RedirectToAction(nameof(Index));
            }
            return View(region);
        }

        // GET: Regions/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();

            var region = await _context.Regions
                .FirstOrDefaultAsync(m => m.RegionId == id);
            if (region == null) return NotFound();

            return View(region);
        }

        // POST: Regions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null) return RedirectToAction(nameof(Index));

            try
            {
                _context.Regions.Remove(region);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Región eliminada correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar: la región tiene territorios relacionados.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RegionExists(short id)
        {
            return _context.Regions.Any(e => e.RegionId == id);
        }
    }
}
