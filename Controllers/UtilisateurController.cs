using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class UtilisateurController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UtilisateurController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Utilisateurs
        public async Task<IActionResult> Index()
        {
            var utilisateurs = await _context.Utilisateurs.ToListAsync();
            return View(utilisateurs);
        }

        // GET: /Utilisateurs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var utilisateur = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.UtilisateurId == id);
            if (utilisateur == null) return NotFound();

            return View(utilisateur);
        }

        // GET: /Utilisateurs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Utilisateurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Utilisateur utilisateur)
        {
            if (ModelState.IsValid)
            {
                utilisateur.ModifDate = DateTime.Now;
                _context.Add(utilisateur);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(utilisateur);
        }

        // GET: /Utilisateurs/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null) return NotFound();

            return View(utilisateur);
        }

        // POST: /Utilisateurs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Utilisateur utilisateur)
        {
            if (id != utilisateur.UtilisateurId) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    utilisateur.ModifDate = DateTime.Now;
                    _context.Update(utilisateur);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Utilisateurs.Any(u => u.UtilisateurId == id)) return NotFound();
                    else throw;
                }
            }
            return View(utilisateur);
        }

        // GET: /Utilisateurs/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var utilisateur = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.UtilisateurId == id);
            if (utilisateur == null) return NotFound();

            return View(utilisateur);
        }

        // POST: /Utilisateurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur != null)
            {
                _context.Utilisateurs.Remove(utilisateur);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
