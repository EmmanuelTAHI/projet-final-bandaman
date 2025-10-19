using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class MatiereController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatiereController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Matiere
        public async Task<IActionResult> Index()
        {
            var matieres = await _context.Matieres
                .Include(m => m.ClasseNiveau)
                .ToListAsync();
            return View(matieres);
        }

        // GET: Matiere/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matiere = await _context.Matieres
                .Include(m => m.ClasseNiveau)
                .FirstOrDefaultAsync(m => m.matCode == id);
            if (matiere == null)
            {
                return NotFound();
            }

            return View(matiere);
        }

        // GET: Matiere/Create
        public async Task<IActionResult> Create()
        {
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation");
            return View();
        }

        // POST: Matiere/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("matCode,matDesignation,matDescription,matCoefficient,matVolumeHoraire,classeCode,matActif")] Matiere matiere)
        {
            if (ModelState.IsValid)
            {
                matiere.modifDate = DateTime.Now;
                matiere.modifUser = User.Identity?.Name ?? "System";
                _context.Add(matiere);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", matiere.classeCode);
            return View(matiere);
        }

        // GET: Matiere/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matiere = await _context.Matieres.FindAsync(id);
            if (matiere == null)
            {
                return NotFound();
            }
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", matiere.classeCode);
            return View(matiere);
        }

        // POST: Matiere/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("matCode,matDesignation,matDescription,matCoefficient,matVolumeHoraire,classeCode,matActif")] Matiere matiere)
        {
            if (id != matiere.matCode)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    matiere.modifDate = DateTime.Now;
                    matiere.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(matiere);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatiereExists(matiere.matCode))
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
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", matiere.classeCode);
            return View(matiere);
        }

        // GET: Matiere/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matiere = await _context.Matieres
                .Include(m => m.ClasseNiveau)
                .FirstOrDefaultAsync(m => m.matCode == id);
            if (matiere == null)
            {
                return NotFound();
            }

            return View(matiere);
        }

        // POST: Matiere/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var matiere = await _context.Matieres.FindAsync(id);
            if (matiere != null)
            {
                _context.Matieres.Remove(matiere);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MatiereExists(string id)
        {
            return _context.Matieres.Any(e => e.matCode == id);
        }
    }
}
