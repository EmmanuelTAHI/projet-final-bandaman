using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class SoutenanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SoutenanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Soutenance
        public async Task<IActionResult> Index()
        {
            var soutenances = await _context.Soutenances
                .Include(s => s.Etudiant)
                .Include(s => s.President)
                .Include(s => s.Rapporteur1)
                .Include(s => s.Rapporteur2)
                .ToListAsync();
            return View(soutenances);
        }

        // GET: Soutenance/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soutenance = await _context.Soutenances
                .Include(s => s.Etudiant)
                .Include(s => s.President)
                .Include(s => s.Rapporteur1)
                .Include(s => s.Rapporteur2)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (soutenance == null)
            {
                return NotFound();
            }

            return View(soutenance);
        }

        // GET: Soutenance/Create
        public async Task<IActionResult> Create()
        {
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom");
            ViewData["ensMatriculePresident"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            ViewData["ensMatriculeRapporteur1"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            ViewData["ensMatriculeRapporteur2"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            return View();
        }

        // POST: Soutenance/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("etuMatricule,titreMemoire,descriptionMemoire,dateSoutenance,heureDebut,heureFin,salle,ensMatriculePresident,ensMatriculeRapporteur1,ensMatriculeRapporteur2,noteSoutenance,noteMemoire,noteFinale,statut,observations")] Soutenance soutenance)
        {
            if (ModelState.IsValid)
            {
                soutenance.modifDate = DateTime.Now;
                soutenance.modifUser = User.Identity?.Name ?? "System";
                _context.Add(soutenance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", soutenance.etuMatricule);
            ViewData["ensMatriculePresident"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculePresident);
            ViewData["ensMatriculeRapporteur1"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur1);
            ViewData["ensMatriculeRapporteur2"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur2);
            return View(soutenance);
        }

        // GET: Soutenance/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soutenance = await _context.Soutenances.FindAsync(id);
            if (soutenance == null)
            {
                return NotFound();
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", soutenance.etuMatricule);
            ViewData["ensMatriculePresident"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculePresident);
            ViewData["ensMatriculeRapporteur1"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur1);
            ViewData["ensMatriculeRapporteur2"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur2);
            return View(soutenance);
        }

        // POST: Soutenance/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,etuMatricule,titreMemoire,descriptionMemoire,dateSoutenance,heureDebut,heureFin,salle,ensMatriculePresident,ensMatriculeRapporteur1,ensMatriculeRapporteur2,noteSoutenance,noteMemoire,noteFinale,statut,observations")] Soutenance soutenance)
        {
            if (id != soutenance.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    soutenance.modifDate = DateTime.Now;
                    soutenance.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(soutenance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SoutenanceExists(soutenance.Id))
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
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", soutenance.etuMatricule);
            ViewData["ensMatriculePresident"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculePresident);
            ViewData["ensMatriculeRapporteur1"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur1);
            ViewData["ensMatriculeRapporteur2"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", soutenance.ensMatriculeRapporteur2);
            return View(soutenance);
        }

        // GET: Soutenance/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soutenance = await _context.Soutenances
                .Include(s => s.Etudiant)
                .Include(s => s.President)
                .Include(s => s.Rapporteur1)
                .Include(s => s.Rapporteur2)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (soutenance == null)
            {
                return NotFound();
            }

            return View(soutenance);
        }

        // POST: Soutenance/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var soutenance = await _context.Soutenances.FindAsync(id);
            if (soutenance != null)
            {
                _context.Soutenances.Remove(soutenance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SoutenanceExists(int id)
        {
            return _context.Soutenances.Any(e => e.Id == id);
        }
    }
}
