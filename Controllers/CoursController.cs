using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class CoursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cours
        public async Task<IActionResult> Index()
        {
            var cours = await _context.Cours
                .Include(c => c.Matiere)
                .Include(c => c.Enseignant)
                .Include(c => c.ClasseNiveau)
                .ToListAsync();
            return View(cours);
        }

        // GET: Cours/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cours = await _context.Cours
                .Include(c => c.Matiere)
                .Include(c => c.Enseignant)
                .Include(c => c.ClasseNiveau)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cours == null)
            {
                return NotFound();
            }

            return View(cours);
        }

        // GET: Cours/Create
        public async Task<IActionResult> Create()
        {
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation");
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation");
            return View();
        }

        // POST: Cours/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("matCode,ensMatricule,classeCode,dateCours,heureDebut,heureFin,salle,contenuCours,observations,coursRealise")] Cours cours)
        {
            if (ModelState.IsValid)
            {
                cours.modifDate = DateTime.Now;
                cours.modifUser = User.Identity?.Name ?? "System";
                _context.Add(cours);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", cours.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", cours.ensMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", cours.classeCode);
            return View(cours);
        }

        // GET: Cours/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cours = await _context.Cours.FindAsync(id);
            if (cours == null)
            {
                return NotFound();
            }
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", cours.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", cours.ensMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", cours.classeCode);
            return View(cours);
        }

        // POST: Cours/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,matCode,ensMatricule,classeCode,dateCours,heureDebut,heureFin,salle,contenuCours,observations,coursRealise")] Cours cours)
        {
            if (id != cours.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    cours.modifDate = DateTime.Now;
                    cours.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(cours);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoursExists(cours.Id))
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
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", cours.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", cours.ensMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", cours.classeCode);
            return View(cours);
        }

        // GET: Cours/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cours = await _context.Cours
                .Include(c => c.Matiere)
                .Include(c => c.Enseignant)
                .Include(c => c.ClasseNiveau)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cours == null)
            {
                return NotFound();
            }

            return View(cours);
        }

        // POST: Cours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cours = await _context.Cours.FindAsync(id);
            if (cours != null)
            {
                _context.Cours.Remove(cours);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CoursExists(int id)
        {
            return _context.Cours.Any(e => e.Id == id);
        }
    }
}
