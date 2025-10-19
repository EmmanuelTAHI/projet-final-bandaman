using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class PaiementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaiementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Paiement
        public async Task<IActionResult> Index()
        {
            var paiements = await _context.Paiements
                .Include(p => p.Inscription)
                .ToListAsync();
            return View(paiements);
        }

        // GET: Paiement/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paiement = await _context.Paiements
                .Include(p => p.Inscription)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paiement == null)
            {
                return NotFound();
            }

            return View(paiement);
        }

        // GET: Paiement/Create
        public async Task<IActionResult> Create()
        {
            ViewData["inscription_id"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Inscriptions, "Id", "Id");
            return View();
        }

        // POST: Paiement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("inscription_id,montant,type_paiement,mode_paiement,date_paiement,numero_recu,banque,reference_transaction,statut,observations")] Paiement paiement)
        {
            if (ModelState.IsValid)
            {
                paiement.date_creation = DateTime.Now;
                _context.Add(paiement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["inscription_id"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Inscriptions, "Id", "Id", paiement.inscription_id);
            return View(paiement);
        }

        // GET: Paiement/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null)
            {
                return NotFound();
            }
            ViewData["inscription_id"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Inscriptions, "Id", "Id", paiement.inscription_id);
            return View(paiement);
        }

        // POST: Paiement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,inscription_id,montant,type_paiement,mode_paiement,date_paiement,numero_recu,banque,reference_transaction,statut,observations")] Paiement paiement)
        {
            if (id != paiement.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paiement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaiementExists(paiement.Id))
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
            ViewData["inscription_id"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Inscriptions, "Id", "Id", paiement.inscription_id);
            return View(paiement);
        }

        // GET: Paiement/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paiement = await _context.Paiements
                .Include(p => p.Inscription)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paiement == null)
            {
                return NotFound();
            }

            return View(paiement);
        }

        // POST: Paiement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement != null)
            {
                _context.Paiements.Remove(paiement);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaiementExists(int id)
        {
            return _context.Paiements.Any(e => e.Id == id);
        }
    }
}
