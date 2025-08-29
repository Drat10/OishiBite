using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models;

namespace OishiBite.Controllers.Admin
{
        public class SpecialDealsController : Controller
        {
            private readonly ApplicationDbContext _context;

            public SpecialDealsController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: Admin/SpecialDeals
            public async Task<IActionResult> Index()
            {
                var deals = await _context.SpecialDeals.ToListAsync();
                return View(deals);
            }

            // GET: Admin/SpecialDeals/Create
            public IActionResult Create()
            {
                return View();
            }

            // POST: Admin/SpecialDeals/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(SpecialDeal deal)
            {
                if (ModelState.IsValid)
                {
                    _context.Add(deal);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(deal);
            }

            // GET: Admin/SpecialDeals/Edit/5
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null) return NotFound();

                var deal = await _context.SpecialDeals.FindAsync(id);
                if (deal == null) return NotFound();

                return View(deal);
            }

            // POST: Admin/SpecialDeals/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, SpecialDeal deal)
            {
                if (id != deal.Id) return NotFound();

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(deal);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!_context.SpecialDeals.Any(e => e.Id == id)) return NotFound();
                        else throw;
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(deal);
            }

            // GET: Admin/SpecialDeals/Delete/5
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null) return NotFound();

                var deal = await _context.SpecialDeals.FirstOrDefaultAsync(m => m.Id == id);
                if (deal == null) return NotFound();

                return View(deal);
            }

            // POST: Admin/SpecialDeals/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var deal = await _context.SpecialDeals.FindAsync(id);
                _context.SpecialDeals.Remove(deal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }
  }

