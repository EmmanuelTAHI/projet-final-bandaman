using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inscription
        public async Task<IActionResult> Index()
        {
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.ClasseNiveau)
                .ToListAsync();
            return View(inscriptions);
        }

        // GET: Inscription/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscription = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.ClasseNiveau)
                .Include(i => i.Paiements)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inscription == null)
            {
                return NotFound();
            }

            return View(inscription);
        }

        // GET: Inscription/Create
        public async Task<IActionResult> Create()
        {
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom");
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation");
            return View();
        }

        // POST: Inscription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("etuMatricule,classeCode,anAcadem,datelnscrip,TotalScolarite,totalRegle")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                inscription.modifDate = DateTime.Now;
                inscription.modifUser = User.Identity?.Name ?? "System";
                _context.Add(inscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", inscription.etuMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", inscription.classeCode);
            return View(inscription);
        }

        // GET: Inscription/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
            {
                return NotFound();
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", inscription.etuMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", inscription.classeCode);
            return View(inscription);
        }

        // POST: Inscription/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,etuMatricule,classeCode,anAcadem,datelnscrip,TotalScolarite,totalRegle")] Inscription inscription)
        {
            if (id != inscription.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    inscription.modifDate = DateTime.Now;
                    inscription.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(inscription);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InscriptionExists(inscription.Id))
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
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", inscription.etuMatricule);
            ViewData["classeCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassesNiveau, "classeCode", "classeDesignation", inscription.classeCode);
            return View(inscription);
        }

        // GET: Inscription/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscription = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.ClasseNiveau)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inscription == null)
            {
                return NotFound();
            }

            return View(inscription);
        }

        // POST: Inscription/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription != null)
            {
                _context.Inscriptions.Remove(inscription);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InscriptionExists(int id)
        {
            return _context.Inscriptions.Any(e => e.Id == id);
        }
    }
}
