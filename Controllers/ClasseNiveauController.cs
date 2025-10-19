using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class ClasseNiveauController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClasseNiveauController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClasseNiveau
        public async Task<IActionResult> Index()
        {
            var classesNiveau = await _context.ClassesNiveau
                .Include(c => c.Filiere)
                .ToListAsync();
            return View(classesNiveau);
        }

        // GET: ClasseNiveau/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var classeNiveau = await _context.ClassesNiveau
                .Include(c => c.Filiere)
                .FirstOrDefaultAsync(m => m.classeCode == id);
            if (classeNiveau == null)
            {
                return NotFound();
            }

            return View(classeNiveau);
        }

        // GET: ClasseNiveau/Create
        public async Task<IActionResult> Create()
        {
            ViewData["filiCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Filieres, "filiCode", "filiDesignation");
            return View();
        }

        // POST: ClasseNiveau/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("classeCode,classeDesignation,filiCode,classeSallePrinci,classeNomDelegue")] ClasseNiveau classeNiveau)
        {
            if (ModelState.IsValid)
            {
                classeNiveau.modifDate = DateTime.Now;
                classeNiveau.modifUser = User.Identity?.Name ?? "System";
                _context.Add(classeNiveau);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["filiCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Filieres, "filiCode", "filiDesignation", classeNiveau.filiCode);
            return View(classeNiveau);
        }

        // GET: ClasseNiveau/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var classeNiveau = await _context.ClassesNiveau.FindAsync(id);
            if (classeNiveau == null)
            {
                return NotFound();
            }
            ViewData["filiCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Filieres, "filiCode", "filiDesignation", classeNiveau.filiCode);
            return View(classeNiveau);
        }

        // POST: ClasseNiveau/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("classeCode,classeDesignation,filiCode,classeSallePrinci,classeNomDelegue")] ClasseNiveau classeNiveau)
        {
            if (id != classeNiveau.classeCode)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    classeNiveau.modifDate = DateTime.Now;
                    classeNiveau.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(classeNiveau);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClasseNiveauExists(classeNiveau.classeCode))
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
            ViewData["filiCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Filieres, "filiCode", "filiDesignation", classeNiveau.filiCode);
            return View(classeNiveau);
        }

        // GET: ClasseNiveau/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var classeNiveau = await _context.ClassesNiveau
                .Include(c => c.Filiere)
                .FirstOrDefaultAsync(m => m.classeCode == id);
            if (classeNiveau == null)
            {
                return NotFound();
            }

            return View(classeNiveau);
        }

        // POST: ClasseNiveau/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var classeNiveau = await _context.ClassesNiveau.FindAsync(id);
            if (classeNiveau != null)
            {
                _context.ClassesNiveau.Remove(classeNiveau);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClasseNiveauExists(string id)
        {
            return _context.ClassesNiveau.Any(e => e.classeCode == id);
        }
    }
}
