using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Controllers
{
    public class CategorieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategorieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Categories
        public async Task<IActionResult> Index()
        {
            var listCategories = await _context.Categories.ToListAsync();
            return View(listCategories); // On enverra la liste à la vue Index.cshtml
        }

        /*============== GESTION D'INSERTION D'UNE NOUVELLE CATEGORIE ==========*/
        // GET: /Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categorie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categorie);
        }
        /* ======== FIN INSERTION D'UNE NOUVELLE CATEGORIE =======*/

        /* ======== GESTION DE MODIFICATION DE CATEGORIE =======*/
        // GET: /Categories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
                return NotFound();

            return View(categorie);
        }

        // POST: /Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Categorie categorie)
        {
            if (id != categorie.CategorieId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categorie);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Categories.Any(c => c.CategorieId == id))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(categorie);
        }
        /* ======== FIN GESTION DE MODIFICATION DE CATEGORIE =======*/

        /* ======== GESTION DE SUPPRESSION DE CATEGORIE =======*/
        // GET: /Categories/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var categorie = await _context.Categories
                                          .FirstOrDefaultAsync(c => c.CategorieId == id);
            if (categorie == null)
                return NotFound();

            return View(categorie);
        }

        // POST: /Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie != null)
            {
                _context.Categories.Remove(categorie);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        /* ======== FIN GESTION DE SUPPRESSION DE CATEGORIE =======*/

        /* ========  GESTION DE CONSULTATION DE DETAILS DE CATEGORIE =======*/
        // GET: /Categories/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var categorie = await _context.Categories.FirstOrDefaultAsync(c => c.CategorieId == id);

            if (categorie == null)
                return NotFound();

            return View(categorie);
        }
        /* ======== FIN GESTION DE CONSULTATION DE DETAILS DE CATEGORIE =======*/

    }
}
