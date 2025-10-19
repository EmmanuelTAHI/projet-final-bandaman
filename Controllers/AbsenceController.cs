using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class AbsenceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AbsenceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Absence
        public async Task<IActionResult> Index()
        {
            var absences = await _context.Absences
                .Include(a => a.Etudiant)
                .Include(a => a.Cours)
                .ToListAsync();
            return View(absences);
        }

        // GET: Absence/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var absence = await _context.Absences
                .Include(a => a.Etudiant)
                .Include(a => a.Cours)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (absence == null)
            {
                return NotFound();
            }

            return View(absence);
        }

        // GET: Absence/Create
        public async Task<IActionResult> Create()
        {
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom");
            ViewData["coursId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Cours, "Id", "contenuCours");
            return View();
        }

        // POST: Absence/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("etuMatricule,coursId,dateAbsence,typeAbsence,motif,justificatif,absenceJustifiee")] Absence absence)
        {
            if (ModelState.IsValid)
            {
                absence.modifDate = DateTime.Now;
                absence.modifUser = User.Identity?.Name ?? "System";
                _context.Add(absence);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", absence.etuMatricule);
            ViewData["coursId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Cours, "Id", "contenuCours", absence.coursId);
            return View(absence);
        }

        // GET: Absence/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var absence = await _context.Absences.FindAsync(id);
            if (absence == null)
            {
                return NotFound();
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", absence.etuMatricule);
            ViewData["coursId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Cours, "Id", "contenuCours", absence.coursId);
            return View(absence);
        }

        // POST: Absence/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,etuMatricule,coursId,dateAbsence,typeAbsence,motif,justificatif,absenceJustifiee")] Absence absence)
        {
            if (id != absence.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    absence.modifDate = DateTime.Now;
                    absence.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(absence);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AbsenceExists(absence.Id))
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
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", absence.etuMatricule);
            ViewData["coursId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Cours, "Id", "contenuCours", absence.coursId);
            return View(absence);
        }

        // GET: Absence/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var absence = await _context.Absences
                .Include(a => a.Etudiant)
                .Include(a => a.Cours)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (absence == null)
            {
                return NotFound();
            }

            return View(absence);
        }

        // POST: Absence/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var absence = await _context.Absences.FindAsync(id);
            if (absence != null)
            {
                _context.Absences.Remove(absence);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AbsenceExists(int id)
        {
            return _context.Absences.Any(e => e.Id == id);
        }
    }
}
