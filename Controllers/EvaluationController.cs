using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class EvaluationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EvaluationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Evaluation
        public async Task<IActionResult> Index()
        {
            var evaluations = await _context.Evaluations
                .Include(e => e.Etudiant)
                .Include(e => e.Matiere)
                .Include(e => e.Enseignant)
                .ToListAsync();
            return View(evaluations);
        }

        // GET: Evaluation/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluations
                .Include(e => e.Etudiant)
                .Include(e => e.Matiere)
                .Include(e => e.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (evaluation == null)
            {
                return NotFound();
            }

            return View(evaluation);
        }

        // GET: Evaluation/Create
        public async Task<IActionResult> Create()
        {
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom");
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation");
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom");
            return View();
        }

        // POST: Evaluation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("etuMatricule,matCode,ensMatricule,anAcadem,typeEvaluation,dateEvaluation,note,noteMax,commentaires,noteDefinitive")] Evaluation evaluation)
        {
            if (ModelState.IsValid)
            {
                evaluation.modifDate = DateTime.Now;
                evaluation.modifUser = User.Identity?.Name ?? "System";
                _context.Add(evaluation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", evaluation.etuMatricule);
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", evaluation.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", evaluation.ensMatricule);
            return View(evaluation);
        }

        // GET: Evaluation/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluations.FindAsync(id);
            if (evaluation == null)
            {
                return NotFound();
            }
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", evaluation.etuMatricule);
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", evaluation.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", evaluation.ensMatricule);
            return View(evaluation);
        }

        // POST: Evaluation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,etuMatricule,matCode,ensMatricule,anAcadem,typeEvaluation,dateEvaluation,note,noteMax,commentaires,noteDefinitive")] Evaluation evaluation)
        {
            if (id != evaluation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    evaluation.modifDate = DateTime.Now;
                    evaluation.modifUser = User.Identity?.Name ?? "System";
                    _context.Update(evaluation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EvaluationExists(evaluation.Id))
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
            ViewData["etuMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Etudiants, "etuMatricule", "etuNom", evaluation.etuMatricule);
            ViewData["matCode"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Matieres, "matCode", "matDesignation", evaluation.matCode);
            ViewData["ensMatricule"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Enseignants, "ensMatricule", "ensNom", evaluation.ensMatricule);
            return View(evaluation);
        }

        // GET: Evaluation/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluation = await _context.Evaluations
                .Include(e => e.Etudiant)
                .Include(e => e.Matiere)
                .Include(e => e.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (evaluation == null)
            {
                return NotFound();
            }

            return View(evaluation);
        }

        // POST: Evaluation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluation = await _context.Evaluations.FindAsync(id);
            if (evaluation != null)
            {
                _context.Evaluations.Remove(evaluation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EvaluationExists(int id)
        {
            return _context.Evaluations.Any(e => e.Id == id);
        }
    }
}
