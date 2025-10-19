using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class HonoraireController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HonoraireController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Honoraire
        public async Task<IActionResult> Index()
        {
            var honoraires = await _context.Honoraires
                .Include(h => h.Enseignant)
                .ToListAsync();
            return View(honoraires);
        }

        // GET: Honoraire/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var honoraire = await _context.Honoraires
                .Include(h => h.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (honoraire == null)
            {
                return NotFound();
            }

            return View(honoraire);
        }

        // GET: Honoraire/Create
        public async Task<IActionResult> Create()
        {
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            return View();
        }

        // POST: Honoraire/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ensMatricule,anAcadem,mois,montantHeures,nombreHeures,tauxHoraire,montantTotal,montantVerse,dateVersement,statut,observations")] Honoraire honoraire)
        {
            if (ModelState.IsValid)
            {
                honoraire.modifDate = DateTime.Now;
                honoraire.modifUser = User.Identity?.Name ?? "System";
                _context.Add(honoraire);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", honoraire.ensMatricule);
            return View(honoraire);
        }

        // GET: Honoraire/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var honoraire = await _context.Honoraires.FindAsync(id);
            if (honoraire == null)
            {
                return NotFound();
            }
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", honoraire.ensMatricule);
            return View(honoraire);
        }

        // POST: Honoraire/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ensMatricule,anAcadem,mois,montantHeures,nombreHeures,tauxHoraire,montantTotal,montantVerse,dateVersement,statut,observations")] Honoraire honoraire)
        {
            if (id != honoraire.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    honoraire.modifDate = DateTime.Now;
                    honoraire.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(honoraire);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HonoraireExists(honoraire.Id))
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
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", honoraire.ensMatricule);
            return View(honoraire);
        }

        // GET: Honoraire/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var honoraire = await _context.Honoraires
                .Include(h => h.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (honoraire == null)
            {
                return NotFound();
            }

            return View(honoraire);
        }

        // POST: Honoraire/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var honoraire = await _context.Honoraires.FindAsync(id);
            if (honoraire != null)
            {
                _context.Honoraires.Remove(honoraire);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HonoraireExists(int id)
        {
            return _context.Honoraires.Any(e => e.Id == id);
        }
    }
}
