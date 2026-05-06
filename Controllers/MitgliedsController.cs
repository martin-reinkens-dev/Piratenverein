using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mitgliederverwaltung.Models;

namespace Mitgliederverwaltung.Controllers
{
    public class MitgliedsController : Controller
    {
        private readonly MitgliederDbContext _context;

        public MitgliedsController(MitgliederDbContext context)
        {
            _context = context;
        }

        // GET: Mitglieds
        public async Task<IActionResult> Index()
        {
            return View(await _context.Mitglied.ToListAsync());
        }

        // GET: Mitglieds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mitglied = await _context.Mitglied
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mitglied == null)
            {
                return NotFound();
            }

            return View(mitglied);
        }

        // GET: Mitglieds/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mitglieds/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Nachname,Spitzname,Alter,hatBezahlt")] Mitglied mitglied)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mitglied);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mitglied);
        }

        // GET: Mitglieds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mitglied = await _context.Mitglied.FindAsync(id);
            if (mitglied == null)
            {
                return NotFound();
            }
            return View(mitglied);
        }

        // POST: Mitglieds/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Nachname,Spitzname,Alter,hatBezahlt")] Mitglied mitglied)
        {
            if (id != mitglied.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mitglied);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MitgliedExists(mitglied.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(mitglied);
        }

        // GET: Mitglieds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mitglied = await _context.Mitglied
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mitglied == null)
            {
                return NotFound();
            }

            return View(mitglied);
        }

        // POST: Mitglieds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mitglied = await _context.Mitglied.FindAsync(id);
            if (mitglied != null)
            {
                _context.Mitglied.Remove(mitglied);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MitgliedExists(int id)
        {
            return _context.Mitglied.Any(e => e.Id == id);
        }
    }
}
